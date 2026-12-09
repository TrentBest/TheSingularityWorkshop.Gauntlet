using System.Text.Json;
using Xunit;
using TheSingularityWorkshop.Gauntlet;

namespace Gauntlet.Core.Tests;

public sealed class DependencyGraphEvaluatorTests
{
    private const string Digest = "sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string Commit = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
    private const int MaxStages = 256;
    private const int MaxIdentifierLength = 256;
    private const int MaxDependencyEdges = 4096;
    private const int MaxValidationErrors = 64;

    [Fact]
    public void Validates_dag_and_returns_deterministic_topological_order()
    {
        var graph = Graph(
            Stage("join", ["left", "right"], status: DependencyStageStatus.Blocked),
            Stage("right", ["core"], status: DependencyStageStatus.Blocked),
            Stage("left", ["core"], status: DependencyStageStatus.Blocked),
            Stage("core"));

        var result = DependencyGraphEvaluator.Validate(graph);

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Errors));
        Assert.Equal(new[] { "core", "left", "right", "join" }, result.TopologicalStageIds);
    }

    [Fact]
    public void Rejects_cycles_and_missing_dependencies()
    {
        var cyclic = Graph(Stage("a", ["b"]), Stage("b", ["a"]));
        var missing = Graph(Stage("a", ["absent"]));

        Assert.Contains(DependencyGraphEvaluator.Validate(cyclic).Errors, x => x.Contains("cycle", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(DependencyGraphEvaluator.Validate(missing).Errors, x => x.Contains("missing upstream", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Rejects_duplicate_ids_and_unknown_status_values()
    {
        var duplicate = Graph(Stage("same"), Stage("same"));
        var unknown = Graph(Stage("unknown", status: (DependencyStageStatus)999));

        Assert.Contains(DependencyGraphEvaluator.Validate(duplicate).Errors, x => x.Contains("Duplicate stage ID", StringComparison.Ordinal));
        Assert.False(DependencyGraphEvaluator.Validate(unknown).IsValid);
    }

    [Fact]
    public void Passed_requires_fully_bound_accepted_evidence()
    {
        var graph = Graph(Stage("core", status: DependencyStageStatus.Passed) with { Evidence = null });

        var result = DependencyGraphEvaluator.Validate(graph);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.Contains("accepted", StringComparison.Ordinal));
    }

    [Fact]
    public void Accepted_evidence_must_bind_the_exact_pipeline_and_stage_attempt()
    {
        var valid = Stage("core", status: DependencyStageStatus.Passed);
        var wrongPipeline = Graph(valid with
        {
            Evidence = valid.Evidence! with { PipelineAttemptId = "pipeline-attempt-old" }
        });
        var replayedStageAttempt = Graph(valid with { AttemptId = "attempt-retry-2" });

        Assert.False(DependencyGraphEvaluator.Validate(wrongPipeline).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(replayedStageAttempt).IsValid);
    }

    [Fact]
    public void Accepted_evidence_must_bind_the_exact_candidate_identity()
    {
        var valid = Stage("core", status: DependencyStageStatus.Passed);
        var changedCandidate = valid with
        {
            Candidate = valid.Candidate with { SourceCommitSha = "cccccccccccccccccccccccccccccccccccccccc" }
        };
        var graph = Graph(changedCandidate);
        var missingBinding = Graph(valid with
        {
            Evidence = valid.Evidence! with { CandidateIdentityDigest = null }
        });

        Assert.False(DependencyGraphEvaluator.Validate(graph).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(missingBinding).IsValid);
    }

    [Fact]
    public void Accepted_evidence_requires_distinct_provider_and_campaign_attempt_identities()
    {
        var valid = Stage("core", status: DependencyStageStatus.Passed);
        var missingProviderAttempt = Graph(valid with
        {
            Evidence = valid.Evidence! with { ProviderRunAttempt = 0 }
        });
        var missingCampaignAttempt = Graph(valid with
        {
            Evidence = valid.Evidence! with { GauntletRunAttempt = 0 }
        });
        var missingRunnerVersion = Graph(valid with
        {
            Evidence = valid.Evidence! with { GauntletVersion = null }
        });
        var missingProviderRunId = Graph(valid with
        {
            Evidence = valid.Evidence! with { ProviderRunId = "" }
        });
        var missingCampaignRunId = Graph(valid with
        {
            Evidence = valid.Evidence! with { GauntletRunId = null }
        });

        Assert.False(DependencyGraphEvaluator.Validate(missingProviderAttempt).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(missingCampaignAttempt).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(missingRunnerVersion).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(missingProviderRunId).IsValid);
        Assert.False(DependencyGraphEvaluator.Validate(missingCampaignRunId).IsValid);
    }

    [Fact]
    public void Accepted_evidence_requires_an_evidence_bundle_digest_and_reference()
    {
        var evidence = Stage("core", status: DependencyStageStatus.Passed).Evidence!;
        var graph = Graph(Stage("core", status: DependencyStageStatus.Passed) with
        {
            Evidence = evidence with { EvidenceBundleDigest = null, EvidenceReference = null }
        });

        Assert.False(DependencyGraphEvaluator.Validate(graph).IsValid);
    }

    [Fact]
    public void Rejects_a_downstream_attempt_started_before_its_prerequisite_passes()
    {
        var graph = Graph(
            Stage("core", status: DependencyStageStatus.Failed),
            Stage("downstream", ["core"], status: DependencyStageStatus.Running));

        Assert.False(DependencyGraphEvaluator.Validate(graph).IsValid);
    }

    [Fact]
    public void Join_is_not_eligible_until_every_upstream_stage_passes()
    {
        var graph = Graph(
            Stage("core", status: DependencyStageStatus.Passed),
            Stage("ui", ["core"], status: DependencyStageStatus.NotYetRun),
            Stage("join", ["core", "ui"], status: DependencyStageStatus.Blocked));

        Assert.True(DependencyGraphEvaluator.IsEligible(graph, "ui"));
        Assert.False(DependencyGraphEvaluator.IsEligible(graph, "join"));
    }

    [Fact]
    public void Optional_upstream_still_blocks_its_declared_downstream_stage()
    {
        var graph = Graph(
            Stage("core"),
            Stage("optional", status: DependencyStageStatus.Failed) with { Required = false },
            Stage("dependent", ["optional"], status: DependencyStageStatus.Blocked));

        var validation = DependencyGraphEvaluator.Validate(graph);

        Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Errors));
        Assert.False(DependencyGraphEvaluator.IsEligible(graph, "dependent"));
        Assert.Equal(DependencyGraphStatus.Blocked, DependencyGraphEvaluator.Evaluate(graph).Status);
    }

    [Fact]
    public void Failed_stage_blocks_descendant_but_not_independent_branch()
    {
        var graph = Graph(
            Stage("core", status: DependencyStageStatus.Failed),
            Stage("downstream", ["core"], status: DependencyStageStatus.Blocked),
            Stage("independent", status: DependencyStageStatus.NotYetRun));

        Assert.False(DependencyGraphEvaluator.IsEligible(graph, "downstream"));
        Assert.True(DependencyGraphEvaluator.IsEligible(graph, "independent"));
        Assert.Equal(DependencyGraphStatus.Failed, DependencyGraphEvaluator.Evaluate(graph).Status);
    }

    [Theory]
    [InlineData(DependencyStageStatus.Invalid, DependencyGraphStatus.Invalid)]
    [InlineData(DependencyStageStatus.Untrusted, DependencyGraphStatus.Untrusted)]
    [InlineData(DependencyStageStatus.Incomplete, DependencyGraphStatus.Incomplete)]
    [InlineData(DependencyStageStatus.Failed, DependencyGraphStatus.Failed)]
    [InlineData(DependencyStageStatus.Blocked, DependencyGraphStatus.Blocked)]
    [InlineData(DependencyStageStatus.Running, DependencyGraphStatus.Running)]
    [InlineData(DependencyStageStatus.NotYetRun, DependencyGraphStatus.NotYetRun)]
    public void Aggregate_preserves_fail_closed_precedence(
        DependencyStageStatus stageStatus,
        DependencyGraphStatus expected)
    {
        var graph = stageStatus == DependencyStageStatus.Blocked
            ? Graph(Stage("upstream"), Stage("core", ["upstream"], status: stageStatus))
            : Graph(Stage("core", status: stageStatus));

        Assert.Equal(expected, DependencyGraphEvaluator.Evaluate(graph).Status);
    }

    [Fact]
    public void Evidence_quality_failure_cannot_be_hidden_by_a_campaign_failure()
    {
        var graph = Graph(
            Stage("failed", status: DependencyStageStatus.Failed),
            Stage("untrusted", status: DependencyStageStatus.Untrusted));

        Assert.Equal(DependencyGraphStatus.Untrusted, DependencyGraphEvaluator.Evaluate(graph).Status);
    }

    [Theory]
    [InlineData(DependencyStageStatus.NotYetRun)]
    [InlineData(DependencyStageStatus.Running)]
    [InlineData(DependencyStageStatus.Incomplete)]
    [InlineData(DependencyStageStatus.Passed)]
    [InlineData(DependencyStageStatus.Failed)]
    public void Rejected_evidence_cannot_be_hidden_by_a_non_rejection_stage_status(DependencyStageStatus status)
    {
        var graph = Graph(Stage("core", status: status) with
        {
            Evidence = new DependencyStageEvidence(
                "standard", 1, Digest, "run-core", Digest, "provider",
                DependencyEvidenceState.Rejected)
        });

        var validation = DependencyGraphEvaluator.Validate(graph);

        Assert.False(validation.IsValid);
        Assert.Contains(validation.Errors, error => error.Contains("rejected evidence", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(DependencyStageStatus.Invalid, DependencyGraphStatus.Invalid)]
    [InlineData(DependencyStageStatus.Untrusted, DependencyGraphStatus.Untrusted)]
    public void Rejected_evidence_is_visible_as_its_explicit_failure_state(
        DependencyStageStatus stageStatus,
        DependencyGraphStatus graphStatus)
    {
        var graph = Graph(Stage("core", status: stageStatus) with
        {
            Evidence = new DependencyStageEvidence(
                "standard", 1, Digest, "run-core", Digest, "provider",
                DependencyEvidenceState.Rejected)
        });

        var projection = DependencyGraphReadOnlyProjection.Create(graph);

        Assert.True(projection.IsStructurallyValid);
        Assert.Equal(graphStatus, projection.Status);
        Assert.Equal(DependencyEvidenceState.Rejected, projection.Stages.Single().EvidenceValidationState);
    }

    [Fact]
    public void Read_only_projection_is_order_independent_for_equivalent_graphs()
    {
        var first = Graph(
            Stage("join", ["left", "right"], status: DependencyStageStatus.Blocked),
            Stage("right", ["core"], status: DependencyStageStatus.Blocked),
            Stage("left", ["core"], status: DependencyStageStatus.Blocked),
            Stage("core"));
        var reordered = Graph(
            Stage("core"),
            Stage("left", ["core"], status: DependencyStageStatus.Blocked),
            Stage("right", ["core"], status: DependencyStageStatus.Blocked),
            Stage("join", ["right", "left"], status: DependencyStageStatus.Blocked));

        var firstProjection = DependencyGraphReadOnlyProjection.Create(first);
        var reorderedProjection = DependencyGraphReadOnlyProjection.Create(reordered);

        Assert.Equal(first.SnapshotDigest, reordered.SnapshotDigest);
        Assert.Equal(
            JsonSerializer.Serialize(firstProjection),
            JsonSerializer.Serialize(reorderedProjection));
    }

    [Fact]
    public void Rejects_graphs_without_required_stages()
    {
        var graph = Graph(Stage("optional") with { Required = false });

        Assert.False(DependencyGraphEvaluator.Validate(graph).IsValid);
    }

    [Fact]
    public void Snapshot_digest_is_order_independent_but_detects_content_mutation()
    {
        var first = Graph(Stage("b"), Stage("a"));
        var reordered = Graph(Stage("a"), Stage("b"));
        var tampered = first with
        {
            Stages = first.Stages.Select(stage => stage.StageId == "a"
                ? Stage("a", status: DependencyStageStatus.Failed)
                : stage).ToArray()
        };

        Assert.Equal(first.SnapshotDigest, reordered.SnapshotDigest);
        Assert.Equal(DependencyGraphSnapshotIntegrity.SerializeCanonical(first), DependencyGraphSnapshotIntegrity.SerializeCanonical(reordered));
        Assert.True(DependencyGraphSnapshotIntegrity.Verify(first));
        Assert.False(DependencyGraphSnapshotIntegrity.Verify(tampered));
        Assert.False(DependencyGraphEvaluator.Validate(tampered).IsValid);
    }

    [Fact]
    public void Snapshot_copies_stage_collection()
    {
        var stages = new List<DependencyStage> { Stage("core") };
        var graph = DependencyGraphSnapshotIntegrity.Seal(new DependencyGraphSnapshot(DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", Digest, "pipeline-attempt-1", stages));
        stages.Clear();

        Assert.Single(graph.Stages);
    }

    [Fact]
    public void Record_updates_defensively_copy_replacement_collections()
    {
        var upstream = new List<string> { "core" };
        var stage = Stage("ui") with { UpstreamStageIds = upstream };
        upstream.Add("unexpected");

        var stages = new List<DependencyStage> { Stage("core") };
        var graph = Graph(Stage("initial")) with { Stages = stages };
        stages.Clear();

        Assert.Equal(new[] { "core" }, stage.UpstreamStageIds);
        Assert.Single(graph.Stages);
    }


    [Fact]
    public void Accepts_the_exact_schema_v1_stage_limit()
    {
        var stages = Enumerable.Range(0, MaxStages)
            .Select(index => Stage($"stage-{index:D3}"))
            .ToArray();

        var validation = DependencyGraphEvaluator.Validate(Graph(stages));

        Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Errors));
        Assert.Equal(MaxStages, validation.TopologicalStageIds.Count);
    }

    [Fact]
    public void Rejects_one_stage_over_the_schema_v1_limit_before_digest_work()
    {
        var stages = Enumerable.Range(0, MaxStages + 1)
            .Select(index => Stage($"stage-{index:D3}"))
            .ToArray();
        var snapshot = new DependencyGraphSnapshot(
            DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", "not-computed", "pipeline-attempt-1", stages);

        var validation = DependencyGraphEvaluator.Validate(snapshot);

        Assert.False(validation.IsValid);
        Assert.Single(validation.Errors);
        Assert.Contains($"stage count exceeds {MaxStages}", validation.Errors[0]);
    }

    [Fact]
    public void Accepts_the_exact_schema_v1_edge_limit_and_caps_diagnostics()
    {
        var upstream = Enumerable.Range(0, MaxDependencyEdges)
            .Select(index => $"missing-{index:D4}")
            .ToArray();
        var validation = DependencyGraphEvaluator.Validate(Graph(Stage("core", upstream)));

        Assert.False(validation.IsValid);
        Assert.Equal(MaxValidationErrors, validation.Errors.Count);
        Assert.Contains("Additional validation errors omitted", validation.Errors[^1]);
        Assert.DoesNotContain(validation.Errors, error => error.Contains("resource limit", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Rejects_one_edge_over_the_schema_v1_limit_before_digest_work()
    {
        var upstream = Enumerable.Range(0, MaxDependencyEdges + 1)
            .Select(index => $"missing-{index:D4}")
            .ToArray();
        var snapshot = new DependencyGraphSnapshot(
            DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", "not-computed", "pipeline-attempt-1",
            new[] { Stage("core", upstream) });

        var validation = DependencyGraphEvaluator.Validate(snapshot);

        Assert.False(validation.IsValid);
        Assert.Single(validation.Errors);
        Assert.Contains($"total dependency edges exceed {MaxDependencyEdges}", validation.Errors[0]);
    }

    [Fact]
    public void Rejects_oversized_identifiers_before_digest_work()
    {
        var snapshot = new DependencyGraphSnapshot(
            DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", "not-computed", "pipeline-attempt-1",
            new[] { Stage(new string('x', MaxIdentifierLength + 1)) });

        var validation = DependencyGraphEvaluator.Validate(snapshot);

        Assert.False(validation.IsValid);
        Assert.Single(validation.Errors);
        Assert.Contains("oversized identifier or reference", validation.Errors[0]);
    }


    [Fact]
    public void Rejects_oversized_evidence_references_before_digest_work()
    {
        var stage = Stage("core", status: DependencyStageStatus.Passed);
        var evidence = stage.Evidence! with
        {
            EvidenceReference = "https://example.invalid/" + new string('x', 2049)
        };
        var snapshot = new DependencyGraphSnapshot(
            DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", "not-computed", "pipeline-attempt-1",
            new[] { stage with { Evidence = evidence } });

        var validation = DependencyGraphEvaluator.Validate(snapshot);

        Assert.False(validation.IsValid);
        Assert.Single(validation.Errors);
        Assert.Contains("oversized identifier or reference", validation.Errors[0]);
    }

    [Fact]
    public void Bounds_validation_diagnostics_for_many_malformed_stages()
    {
        var graph = Graph(Enumerable.Range(0, MaxStages)
            .Select(_ => Stage(string.Empty)).ToArray());

        var validation = DependencyGraphEvaluator.Validate(graph);

        Assert.False(validation.IsValid);
        Assert.Equal(MaxValidationErrors, validation.Errors.Count);
        Assert.Contains("Additional validation errors omitted", validation.Errors[^1]);
    }

    private static DependencyGraphSnapshot Graph(params DependencyStage[] stages) =>
        DependencyGraphSnapshotIntegrity.Seal(
            new DependencyGraphSnapshot(DependencyGraphSnapshot.CurrentSchemaVersion, "snapshot-1", Digest, "pipeline-attempt-1", stages));

    private static DependencyStage Stage(
        string id,
        string[]? upstream = null,
        DependencyStageStatus status = DependencyStageStatus.NotYetRun)
    {
        var candidate = new DependencyCandidateIdentity("owner/repo", id, Commit, Digest, null);
        var evidence = status is DependencyStageStatus.Passed or DependencyStageStatus.Failed
            ? new DependencyStageEvidence("standard", 1, Digest, $"run-{id}", Digest, "trusted-provider", DependencyEvidenceState.Accepted, Digest, $"https://example.invalid/evidence/run-{id}", "pipeline-attempt-1", $"attempt-{id}")
            {
                ProviderRunAttempt = 1,
                GauntletVersion = "preview-v1",
                GauntletRunId = $"gauntlet-{id}",
                GauntletRunAttempt = 1,
                CandidateIdentityDigest = DependencyGraphSnapshotIntegrity.ComputeCandidateIdentityDigest(candidate)
            }
            : null;

        return new DependencyStage(
            id,
            candidate,
            upstream ?? [],
            true,
            $"attempt-{id}",
            status,
            evidence);
    }
}
