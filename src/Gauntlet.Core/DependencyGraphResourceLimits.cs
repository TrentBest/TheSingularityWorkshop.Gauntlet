namespace TheSingularityWorkshop.Gauntlet;

/// <summary>Fail-closed resource ceilings for the schema-v1 dependency graph contract.</summary>
/// <remarks>
/// Collection and identifier ceilings are checked before canonical serialization, sorting, and DAG evaluation.
/// The encoded-byte ceiling is checked on the bounded canonical payload before hashing. These are contract
/// limits, not tuning hints; changing them requires a schema/compatibility review.
/// </remarks>
internal static class DependencyGraphResourceLimits
{
    internal const int MaxStages = 256;
    internal const int MaxDependencyEdges = 4096;
    internal const int MaxIdentifierLength = 256;
    internal const int MaxEvidenceReferenceLength = 2048;
    internal const int MaxCanonicalSnapshotBytes = 2 * 1024 * 1024;
    internal const int MaxValidationErrors = 64;

    internal static bool TryValidate(DependencyGraphSnapshot snapshot, out string error)
    {
        if (snapshot.Stages is null)
        {
            error = "Dependency graph resource limit: stage collection is missing.";
            return false;
        }

        if (snapshot.Stages.Count > MaxStages)
        {
            error = $"Dependency graph resource limit: stage count exceeds {MaxStages}.";
            return false;
        }

        if (!Within(snapshot.SnapshotId) || !Within(snapshot.PipelineAttemptId))
        {
            error = $"Dependency graph resource limit: snapshot and pipeline identifiers must not exceed {MaxIdentifierLength} characters.";
            return false;
        }

        var edgeCount = 0;
        foreach (var stage in snapshot.Stages)
        {
            if (stage is null)
                continue;

            if (!Within(stage.StageId) || !Within(stage.AttemptId) ||
                stage.Candidate is { } candidate && !CandidateWithin(candidate) ||
                stage.Evidence is { } evidence && !EvidenceWithin(evidence))
            {
                error = $"Dependency graph resource limit: stage '{SafeLabel(stage.StageId)}' contains an oversized identifier or reference.";
                return false;
            }

            var upstream = stage.UpstreamStageIds;
            if (upstream is null)
                continue;

            if (upstream.Count > MaxDependencyEdges - edgeCount)
            {
                error = $"Dependency graph resource limit: total dependency edges exceed {MaxDependencyEdges}.";
                return false;
            }

            edgeCount += upstream.Count;
            foreach (var upstreamId in upstream)
            {
                if (!Within(upstreamId))
                {
                    error = $"Dependency graph resource limit: an upstream stage identifier exceeds {MaxIdentifierLength} characters.";
                    return false;
                }
            }
        }

        error = string.Empty;
        return true;
    }

    internal static void EnsureCandidateIdentityWithinBounds(DependencyCandidateIdentity candidate)
    {
        if (!CandidateWithin(candidate))
            throw new InvalidOperationException($"Dependency candidate identity fields must not exceed {MaxIdentifierLength} characters.");
    }

    private static bool CandidateWithin(DependencyCandidateIdentity candidate) =>
        Within(candidate.Repository) &&
        Within(candidate.PackageId) &&
        Within(candidate.SourceCommitSha) &&
        Within(candidate.ArtifactDigest) &&
        Within(candidate.ManifestDigest);

    private static bool EvidenceWithin(DependencyStageEvidence evidence) =>
        Within(evidence.ProfileId) &&
        Within(evidence.ProfileDigest) &&
        Within(evidence.ProviderRunId) &&
        Within(evidence.ReportDigest) &&
        Within(evidence.ProviderId) &&
        Within(evidence.GauntletVersion) &&
        Within(evidence.GauntletRunId) &&
        Within(evidence.CandidateIdentityDigest) &&
        Within(evidence.EvidenceBundleDigest) &&
        Within(evidence.PipelineAttemptId) &&
        Within(evidence.StageAttemptId) &&
        (evidence.EvidenceReference is null || evidence.EvidenceReference.Length <= MaxEvidenceReferenceLength);

    private static bool Within(string? value) =>
        value is null || value.Length <= MaxIdentifierLength;

    private static string SafeLabel(string? value) =>
        value is null ? "<null>" : value.Length <= 48 ? value : value[..48];
}
