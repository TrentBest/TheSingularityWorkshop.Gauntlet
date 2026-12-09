namespace TheSingularityWorkshop.Gauntlet;

/// <summary>Pure validation and aggregation for versioned dependency graph projections.</summary>
/// <remarks>
/// This type validates projection structure and local evidence bindings. It does not authenticate
/// providers or verify report signatures. It verifies the deterministic snapshot digest, but does not authenticate its issuer, schedule work, or authorize gates.
/// Those trust and policy decisions remain with CiAi.
/// </remarks>
public static class DependencyGraphEvaluator
{
    public static DependencyGraphValidation Validate(DependencyGraphSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!DependencyGraphResourceLimits.TryValidate(snapshot, out var resourceError))
            return new DependencyGraphValidation(false, Array.AsReadOnly(new[] { resourceError }), Array.Empty<string>());

        var errors = new List<string>();

        if (snapshot.SchemaVersion != DependencyGraphSnapshot.CurrentSchemaVersion)
            AddError(errors, $"Unsupported graph schema version: {snapshot.SchemaVersion}.");
        if (string.IsNullOrWhiteSpace(snapshot.SnapshotId))
            AddError(errors, "Snapshot ID is required.");
        if (!DependencyGraphSnapshotIntegrity.Verify(snapshot))
            AddError(errors, "Snapshot digest is missing, malformed, or does not match canonical graph content.");
        if (string.IsNullOrWhiteSpace(snapshot.PipelineAttemptId))
            AddError(errors, "Pipeline attempt ID is required.");
        if (snapshot.Stages is null || snapshot.Stages.Count == 0)
            AddError(errors, "At least one dependency stage is required.");

        var stages = snapshot.Stages ?? [];
        var byId = new Dictionary<string, DependencyStage>(StringComparer.Ordinal);
        foreach (var stage in stages)
        {
            if (stage is null)
            {
                AddError(errors, "Stage collection contains a null entry.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(stage.StageId))
            {
                AddError(errors, "Every stage requires a stable stage ID.");
                continue;
            }

            if (!byId.TryAdd(stage.StageId, stage))
                AddError(errors, $"Duplicate stage ID: {stage.StageId}.");

            ValidateStage(stage, snapshot.PipelineAttemptId, errors);
        }

        foreach (var stage in byId.Values)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var upstreamId in stage.UpstreamStageIds ?? [])
            {
                if (string.IsNullOrWhiteSpace(upstreamId))
                    AddError(errors, $"Stage '{stage.StageId}' has an empty upstream stage ID.");
                else if (!seen.Add(upstreamId))
                    AddError(errors, $"Stage '{stage.StageId}' repeats upstream stage '{upstreamId}'.");
                else if (string.Equals(stage.StageId, upstreamId, StringComparison.Ordinal))
                    AddError(errors, $"Stage '{stage.StageId}' cannot depend on itself.");
                else if (!byId.ContainsKey(upstreamId))
                    AddError(errors, $"Stage '{stage.StageId}' references missing upstream stage '{upstreamId}'.");
            }
        }

        if (!byId.Values.Any(stage => stage.Required))
            AddError(errors, "At least one required dependency stage is required.");

        foreach (var stage in byId.Values)
        {
            var prerequisitesPassed = (stage.UpstreamStageIds ?? Array.Empty<string>()).All(
                id => byId.TryGetValue(id, out var upstream) && upstream.Status == DependencyStageStatus.Passed);

            if (stage.Status == DependencyStageStatus.Blocked && prerequisitesPassed)
                AddError(errors, $"Stage '{stage.StageId}' is marked blocked although every upstream stage passed.");
            else if (stage.Status != DependencyStageStatus.Blocked && !prerequisitesPassed)
                AddError(errors, $"Stage '{stage.StageId}' must be blocked until every upstream stage passes.");
        }

        var order = TopologicalOrder(byId, errors);
        return new DependencyGraphValidation(errors.Count == 0, errors.AsReadOnly(), order.AsReadOnly());
    }

    public static DependencyGraphEvaluation Evaluate(DependencyGraphSnapshot snapshot)
    {
        var validation = Validate(snapshot);
        if (!validation.IsValid)
        {
            var boundedRequiredCount = snapshot.Stages is { Count: <= DependencyGraphResourceLimits.MaxStages }
                ? snapshot.Stages.Count(x => x is not null && x.Required)
                : 0;
            return new DependencyGraphEvaluation(
                DependencyGraphStatus.Invalid, 0, boundedRequiredCount, validation.Errors);
        }

        var required = snapshot.Stages.Where(x => x.Required).ToArray();
        var passed = required.Count(x => x.Status == DependencyStageStatus.Passed);
        var statuses = required.Select(x => x.Status).ToHashSet();

        // Evidence-quality failures outrank operational outcomes; no bad evidence can be hidden by a failure/pass.
        var aggregate = statuses.Contains(DependencyStageStatus.Invalid) ? DependencyGraphStatus.Invalid
            : statuses.Contains(DependencyStageStatus.Untrusted) ? DependencyGraphStatus.Untrusted
            : statuses.Contains(DependencyStageStatus.Incomplete) ? DependencyGraphStatus.Incomplete
            : statuses.Contains(DependencyStageStatus.Failed) ? DependencyGraphStatus.Failed
            : statuses.Contains(DependencyStageStatus.Blocked) ? DependencyGraphStatus.Blocked
            : statuses.Contains(DependencyStageStatus.Running) ? DependencyGraphStatus.Running
            : statuses.Contains(DependencyStageStatus.NotYetRun) ? DependencyGraphStatus.NotYetRun
            : DependencyGraphStatus.Passed;

        var reasons = aggregate switch
        {
            DependencyGraphStatus.Passed => new[] { "Every required dependency stage has accepted evidence for this snapshot." },
            DependencyGraphStatus.Failed => new[] { "At least one required dependency stage has a validated blocking failure." },
            DependencyGraphStatus.Blocked => new[] { "At least one required dependency stage is blocked by an unmet prerequisite." },
            DependencyGraphStatus.Incomplete => new[] { "Required dependency evidence is incomplete." },
            DependencyGraphStatus.Invalid => new[] { "Dependency evidence or graph structure is invalid." },
            DependencyGraphStatus.Untrusted => new[] { "At least one required dependency stage has untrusted evidence." },
            DependencyGraphStatus.Running => new[] { "At least one required dependency stage is running." },
            _ => new[] { "The pipeline has not started all required dependency stages." }
        };

        return new DependencyGraphEvaluation(aggregate, passed, required.Length, Array.AsReadOnly(reasons));
    }

    /// <summary>Returns whether a stage may start after all declared prerequisites have passed.</summary>
    public static bool IsEligible(DependencyGraphSnapshot snapshot, string stageId)
    {
        var validation = Validate(snapshot);
        if (!validation.IsValid)
            return false;

        var stage = snapshot.Stages.SingleOrDefault(x => string.Equals(x.StageId, stageId, StringComparison.Ordinal));
        if (stage is null || stage.Status != DependencyStageStatus.NotYetRun)
            return false;

        var byId = snapshot.Stages.ToDictionary(x => x.StageId, StringComparer.Ordinal);
        return stage.UpstreamStageIds.All(id => byId[id].Status == DependencyStageStatus.Passed);
    }

    private static void ValidateStage(DependencyStage stage, string pipelineAttemptId, List<string> errors)
    {
        if (stage.Candidate is null)
        {
            AddError(errors, $"Stage '{stage.StageId}' has no candidate identity.");
            return;
        }

        var candidate = stage.Candidate;
        if (!IsRepository(candidate.Repository))
            AddError(errors, $"Stage '{stage.StageId}' has an invalid owner/repository identity.");
        if (string.IsNullOrWhiteSpace(candidate.PackageId))
            AddError(errors, $"Stage '{stage.StageId}' has no package identity.");
        if (!IsCommitSha(candidate.SourceCommitSha))
            AddError(errors, $"Stage '{stage.StageId}' has an invalid source commit SHA.");
        if (!IsSha256(candidate.ArtifactDigest))
            AddError(errors, $"Stage '{stage.StageId}' has an invalid artifact SHA-256 digest.");
        if (candidate.ManifestDigest is not null && !IsSha256(candidate.ManifestDigest))
            AddError(errors, $"Stage '{stage.StageId}' has an invalid manifest SHA-256 digest.");
        if (string.IsNullOrWhiteSpace(stage.AttemptId))
            AddError(errors, $"Stage '{stage.StageId}' has no attempt identity.");
        if (stage.UpstreamStageIds is null)
            AddError(errors, $"Stage '{stage.StageId}' has no upstream dependency collection.");
        if (!Enum.IsDefined(stage.Status))
            AddError(errors, $"Stage '{stage.StageId}' has an unknown status value.");

        var terminalEvidenceRequired = stage.Status is DependencyStageStatus.Passed or DependencyStageStatus.Failed;
        if (terminalEvidenceRequired && !HasAcceptedEvidence(stage.Evidence, candidate, pipelineAttemptId, stage.AttemptId))
            AddError(errors, $"Terminal stage '{stage.StageId}' requires accepted, fully bound campaign evidence.");
        if (stage.Evidence is { } evidence)
        {
            if (!Enum.IsDefined(evidence.ValidationState))
                AddError(errors, $"Stage '{stage.StageId}' has an unknown evidence validation state.");
            if (evidence.ValidationState == DependencyEvidenceState.Accepted)
            {
                if (stage.Status is not (DependencyStageStatus.Passed or DependencyStageStatus.Failed))
                    AddError(errors, $"Stage '{stage.StageId}' cannot carry accepted evidence while its status is '{stage.Status}'.");
                if (string.IsNullOrWhiteSpace(evidence.ProfileId) || evidence.ProfileVersion < 1 ||
                    !IsSha256(evidence.ProfileDigest) || string.IsNullOrWhiteSpace(evidence.ProviderRunId) ||
                    !IsSha256(evidence.ReportDigest) || string.IsNullOrWhiteSpace(evidence.ProviderId) ||
                    evidence.ProviderRunAttempt < 1 || string.IsNullOrWhiteSpace(evidence.GauntletVersion) ||
                    string.IsNullOrWhiteSpace(evidence.GauntletRunId) || evidence.GauntletRunAttempt < 1 ||
                    !IsSha256(evidence.CandidateIdentityDigest) ||
                    !string.Equals(evidence.CandidateIdentityDigest, DependencyGraphSnapshotIntegrity.ComputeCandidateIdentityDigest(candidate), StringComparison.Ordinal) ||
                    !IsSha256(evidence.EvidenceBundleDigest) || !IsHttpsReference(evidence.EvidenceReference) ||
                    !string.Equals(evidence.PipelineAttemptId, pipelineAttemptId, StringComparison.Ordinal) ||
                    !string.Equals(evidence.StageAttemptId, stage.AttemptId, StringComparison.Ordinal))
                    AddError(errors, $"Stage '{stage.StageId}' has incomplete accepted evidence identity.");
            }
            else if (evidence.ValidationState == DependencyEvidenceState.Rejected &&
                     stage.Status is not (DependencyStageStatus.Invalid or DependencyStageStatus.Untrusted))
            {
                AddError(errors, $"Stage '{stage.StageId}' has rejected evidence but is not marked Invalid or Untrusted.");
            }
        }
    }

    private static bool HasAcceptedEvidence(
        DependencyStageEvidence? evidence,
        DependencyCandidateIdentity candidate,
        string pipelineAttemptId,
        string stageAttemptId) =>
        evidence is not null &&
        evidence.ValidationState == DependencyEvidenceState.Accepted &&
        string.Equals(evidence.CandidateIdentityDigest, DependencyGraphSnapshotIntegrity.ComputeCandidateIdentityDigest(candidate), StringComparison.Ordinal) &&
        string.Equals(evidence.PipelineAttemptId, pipelineAttemptId, StringComparison.Ordinal) &&
        string.Equals(evidence.StageAttemptId, stageAttemptId, StringComparison.Ordinal) &&
        !string.IsNullOrWhiteSpace(evidence.ProfileId) &&
        evidence.ProfileVersion > 0 &&
        IsSha256(evidence.ProfileDigest) &&
        !string.IsNullOrWhiteSpace(evidence.ProviderRunId) &&
        evidence.ProviderRunAttempt > 0 &&
        !string.IsNullOrWhiteSpace(evidence.GauntletVersion) &&
        !string.IsNullOrWhiteSpace(evidence.GauntletRunId) &&
        evidence.GauntletRunAttempt > 0 &&
        IsSha256(evidence.ReportDigest) &&
        !string.IsNullOrWhiteSpace(evidence.ProviderId) &&
        IsSha256(evidence.EvidenceBundleDigest) &&
        IsHttpsReference(evidence.EvidenceReference);

    private static List<string> TopologicalOrder(
        IReadOnlyDictionary<string, DependencyStage> stages,
        List<string> errors)
    {
        var indegree = stages.Keys.ToDictionary(id => id, _ => 0, StringComparer.Ordinal);
        var downstream = stages.Keys.ToDictionary(id => id, _ => new List<string>(), StringComparer.Ordinal);

        foreach (var stage in stages.Values)
        foreach (var upstreamId in stage.UpstreamStageIds ?? [])
        {
            if (!stages.ContainsKey(upstreamId))
                continue;
            indegree[stage.StageId]++;
            downstream[upstreamId].Add(stage.StageId);
        }

        var ready = new SortedSet<string>(indegree.Where(x => x.Value == 0).Select(x => x.Key), StringComparer.Ordinal);
        var order = new List<string>(stages.Count);
        while (ready.Count > 0)
        {
            var current = ready.Min!;
            ready.Remove(current);
            order.Add(current);
            foreach (var next in downstream[current].OrderBy(x => x, StringComparer.Ordinal))
                if (--indegree[next] == 0)
                    ready.Add(next);
        }

        if (order.Count != stages.Count)
            AddError(errors, "Dependency graph contains a cycle.");
        return order;
    }

    private static void AddError(List<string> errors, string message)
    {
        if (errors.Count < DependencyGraphResourceLimits.MaxValidationErrors - 1)
            errors.Add(message);
        else if (errors.Count == DependencyGraphResourceLimits.MaxValidationErrors - 1)
            errors.Add("Additional validation errors omitted by the schema-v1 diagnostic limit.");
    }

    private static bool IsRepository(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        value.Split('/') is [var owner, var repo] &&
        !string.IsNullOrWhiteSpace(owner) &&
        !string.IsNullOrWhiteSpace(repo);

    private static bool IsCommitSha(string? value) =>
        value is { Length: 40 or 64 } && value.All(Uri.IsHexDigit);

    private static bool IsHttpsReference(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.IsDefaultPort &&
        string.IsNullOrEmpty(uri.UserInfo) &&
        string.IsNullOrEmpty(uri.Fragment);

    private static bool IsSha256(string? value) =>
        value is { Length: 71 } &&
        value.StartsWith("sha256:", StringComparison.Ordinal) &&
        value[7..].All(character => character is >= '0' and <= '9' or >= 'a' and <= 'f');
}
