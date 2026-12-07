# CiAi evidence handoff for the dependency machine

**Status:** integration contract only; no production provider adapter or candidate execution is enabled.

This document connects the Gauntlet dependency snapshot to the existing CiAi exact-run evidence lane. It does not create a second authorization ledger or treat a Gauntlet status as trusted evidence.

## Authority split

- **Gauntlet** owns campaign profiles, trusted probes, findings, scoring inputs, and immutable campaign reports.
- **The host adapter** owns isolation, resource enforcement, credentials, process-tree termination, and cleanup. The current in-process runner is only for Gauntlet-owned trusted probes.
- **CiAi** owns authenticated GitHub/provider retrieval, exact-run provenance validation, independent Gauntlet report/receipt validation, replay/freshness checks, and gate policy.
- **The dependency-machine renderer** consumes a read-only projection. It does not schedule work or authorize a gate.

The optional `CiAi.WithGauntlet()` registration is declarative discovery/configuration only. It does not execute a campaign, fetch a report, or make candidate-controlled execution safe.

## Required handoff sequence

1. A trusted host starts an explicitly selected immutable Gauntlet profile for one exact candidate and records the profile ID, version, and digest.
2. The host runs the campaign only inside a separately qualified isolation boundary. GitHub Actions may orchestrate and transport evidence but must not execute untrusted candidate code in its orchestration job.
3. Gauntlet emits an immutable report and, when candidate execution is eventually qualified, a host receipt. The report and receipt must be independently retrievable as exact artifacts with provider-observed digests.
4. CiAi collects the exact GitHub workflow run **and attempt**, all jobs, and the provenance artifact through its trusted provider boundary. It validates repository, candidate checkout SHA, workflow path/ref/SHA, event identity, completeness, and protected workflow-definition trust. Pull-request head/base/merge identities remain distinct.
5. CiAi independently validates the Gauntlet report schema and digest, profile identity, Gauntlet version, exact candidate identity, run/attempt binding, evidence completeness, provider/host receipt authenticity, freshness, and replay state.
6. Only after that validation may CiAi publish a typed accepted/rejected evidence decision to the dependency graph. Missing, stale, incomplete, mismatched, conflicting, invalid, or untrusted evidence is non-passing.
7. The renderer displays that projection as a status view. A green stage or badge is not a permission to execute, merge, publish, release, or deploy.

## Identity mapping

| Dependency-machine field | Required source / rule |
|---|---|
| `DependencyCandidateIdentity.Repository` | Canonical owner/repository from the independently observed CiAi run |
| `DependencyStageEvidence.CandidateIdentityDigest` | SHA-256 of the canonical `DependencyCandidateIdentity` record; evaluator recomputes and compares it to the containing stage candidate |
| `PackageId` | Exact dependency/package identity from the pinned dependency graph; never inferred from a display label |
| `SourceCommitSha` | Exact candidate checkout SHA from validated CiAi provenance, not merely the workflow-definition SHA |
| `ArtifactDigest` | Provider-observed digest of the exact candidate artifact or manifest being tested |
| `ManifestDigest` | Digest of the immutable campaign/profile manifest when the stage contract requires it |
| `DependencyStageEvidence.ProfileId/Version/Digest` | Exact profile selected for the run and independently matched to the report |
| `ProviderRunId` | Exact provider workflow run identifier observed independently by CiAi |
| `ProviderRunAttempt` | One-based attempt number for that provider workflow run; must not be inferred from the run ID |
| `GauntletVersion` | Exact Gauntlet runner implementation version recorded in the report; CiAi must compare it with trusted release/source identity before acceptance |
| `GauntletRunId` | Exact campaign run identity from the immutable Gauntlet report |
| `GauntletRunAttempt` | One-based campaign attempt number from that report; distinct from the provider workflow attempt |
| `ReportDigest` | Independently recomputed digest of the immutable Gauntlet report |
| `ProviderId` | Registered and authenticated provider identity; a string supplied by the report is not authentication |
| `EvidenceBundleDigest` | Provider-observed digest of the complete evidence bundle, including the receipt where required |
| `EvidenceReference` | Exact durable HTTPS reference to the evidence artifact/report |
| `PipelineAttemptId` | Exact pipeline attempt identity; do not substitute `ProviderRunId`/`ProviderRunAttempt` |
| `StageAttemptId` / `DependencyStage.AttemptId` | Unique attempt for this graph stage; must match the validated report binding |

CiAi's `CiWorkflowEvidencePacket` is the exact-run envelope for workflow observations and validated workflow provenance. It is **not** itself a Gauntlet report, a host receipt, or a Gauntlet issuer signature. Its `WorkflowDefinitionTrusted`, `CheckoutVerified`, `EvidenceComplete`, and `IsSuccessful` facts must not be repurposed as proof that the Gauntlet report or host execution is trusted.

In particular, the host must not set workflow-definition trust from a workflow-supplied boolean. CiAi's protected workflow-definition policy and independent provider retrieval remain authoritative. Durable packet reload must re-evaluate trust rather than trusting a serialized decision.

## Existing CiAi implementation mapped to this handoff

The current CiAi development branch already supplies several of the independent inputs above. They are complementary contracts, not one combined Gauntlet acceptance object:

- `CiWorkflowEvidencePacketV2` (`ciai.workflow-evidence.v2`) wraps the exact-run v1 packet with the required-check identities registered by the trusted host. It preserves explicit missing and ambiguous required jobs. Its completeness/success properties are useful evidence facts, but a reloaded packet must still have workflow-definition trust re-evaluated by the host.
- `GitHubActionsWorkflowEvidenceCollector` independently retrieves the workflow definition and attempt-specific job log archive. It hashes both evidence sources and derives the tested checkout SHA from the recorded checkout log rather than assuming that the workflow run's head SHA is the tested checkout.
- `ArtifactManifest` binds a provider-published artifact to repository, source SHA, artifact identity/version, digest, media type, size, retrieval URI, expiry, and optional provider run identity. `ArtifactReceiptAcknowledgement.VerifyAgainst` checks the consumer receipt against that manifest. This correlation is not, by itself, proof of a cryptographic issuer signature or a Gauntlet host receipt.
- `FileArtifactReceiptLedger` and the v2 workflow-evidence outbox provide local durable receipt/delivery and deduplication mechanisms. They are not a remote multi-repository evidence collector.

These existing contracts give the adapter exact provider-run/job evidence including its attempt, tested-checkout identity, and content-addressed artifact/receipt facts. The Gauntlet report contributes a separate campaign run ID/attempt and runner version; neither identity may be substituted for the provider workflow run. The remaining integration work is a deliberate composition step: retrieve the exact Gauntlet report and qualified host receipt, independently validate their profile/candidate/attempt bindings, and only then construct the Gauntlet stage snapshot consumed by the read-only projection. No existing CiAi packet or artifact receipt should be relabeled as a Gauntlet report, host isolation attestation, or issuer signature.

## Stage-state mapping

- `Accepted` evidence validation may be assigned only after CiAi independently validates the exact report and all required receipt/provenance bindings.
- `Rejected` is used for an explicitly invalid, mismatched, stale, replayed, or untrusted report.
- `Pending` is used while independent validation is incomplete.
- `None` means no evidence was supplied; it is not a pass.
- `Passed` is permitted only when the stage's required upstreams have passed and CiAi has accepted the complete exact-attempt evidence.
- `Failed`, `Blocked`, `Incomplete`, `Invalid`, and `Untrusted` must remain distinct. Do not collapse any of them into a green state.

A locally valid snapshot digest proves only that the snapshot matches its own deterministic serialization. It is not an issuer signature. The read-only projection's `IsStructurallyValid` and aggregate `Passed` state are presentation facts, not authorization decisions.

## Current blockers

Candidate-controlled execution remains disabled until a production disposable-VM/strong-isolation host, OS-level resource and network enforcement, process-tree termination, cleanup verification, authenticated receipts, durable replay protection, provider onboarding, and independent adversarial qualification are complete.

The Warlords vector adapter is also awaiting the authoritative golden-vector corpus from Experiences. Do not invent expected events or pin a corpus digest until those exact fixtures exist.

## Contract acceptance tests before implementation

The adapter must prove rejection of at least:

- a different repository, candidate SHA, workflow definition, profile, report digest, run, pipeline attempt, or stage attempt;
- an absent, duplicate, truncated, stale, incomplete, or conflicting provider observation;
- a report whose digest differs from the provider-observed artifact digest;
- a forged, expired, revoked, or replayed receipt;
- a pull-request packet whose head/base/merge-parent identities do not match independent provider observations;
- a workflow-definition trust flag supplied without protected host-side verification;
- a passing report with any required upstream stage missing or not accepted.

Until these contracts and tests are implemented, the integration remains advisory/design-only and no production Gauntlet stage may be marked trusted or required.
