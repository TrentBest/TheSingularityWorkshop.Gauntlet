# Dependency Machine — staged campaigns and badge projection

**Status:** implementation in progress; the initial version-1 graph contract, evidence-quality state projection, and the animated multi-stage preview are implemented on draft PR #8.  
**Related:** [Gauntlet issue #4](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/4), [CiAi evidence handoff contract](CIAI_EVIDENCE_HANDOFF.md), [Read-only projection](READ_ONLY_PROJECTION.md), [Badge Specification](BADGE_SPEC.md), [Autonomous Development Pipeline](AUTONOMOUS_DEVELOPMENT_PIPELINE.md).

## The machine

Evolve the badge from one knight facing one generic course into a deterministic, multi-stage mechanical proving machine. Each dependency is a named stage in an explicit dependency graph. The knight's journey visualizes one exact pipeline attempt through those stages.

Use the broad visual language of an elaborate medieval obstacle course: pendulum axes, rotating drums, swinging hammers, counterweights, trap floors, crushers, gates, and recovery platforms. Artwork and choreography must be original; do not reproduce a film frame, character, costume, actor likeness, or logo.

The complexity and number of stages communicate the size and shape of a package's dependency surface. Large graphs may be grouped into regions with a detailed per-stage report, but required dependencies must never be silently omitted.

## Ownership and authority

| Concern | Owner |
|---|---|
| Dependency graph, topological scheduling, parallel branches, downstream eligibility | CiAi |
| Candidate build and ordinary tests | CI host orchestrated by CiAi |
| Adversarial campaign definitions, probes, findings, run reports | Gauntlet |
| Independent evidence/provenance validation and gate policy | CiAi |
| Stage status projection and deterministic scene mapping | Gauntlet contracts + GUI.SVG renderer |
| Human approval for privileged repository/release actions | Human / existing host adapter |

The badge is a read-only projection. It never runs tests, polls a process, makes a gate decision, or authorizes a downstream stage. Animation is driven only by a validated, immutable pipeline snapshot.

## Pipeline semantics

Every dependency stage carries enough identity to prevent a green result drifting to a different candidate:

- Stable stage ID and repository/package identity.
- Exact source commit SHA.
- Exact artifact digest (and manifest digest when applicable).
- Declared upstream stage IDs.
- Gauntlet campaign profile ID/version/digest, run ID/attempt, and report digest.
- CiAi evidence-bundle digest and HTTPS evidence reference; accepted evidence must bind both.
- Evidence provider identity and trust/validation outcome.
- Accepted evidence carries a candidate identity digest, provider workflow run ID/attempt, Gauntlet runner version, Gauntlet campaign run ID/attempt, `PipelineAttemptId`, and per-stage `StageAttemptId`. The evaluator recomputes and compares the candidate digest against the containing candidate and compares pipeline/stage attempt IDs against the snapshot/stage; it requires the provider and Gauntlet identity fields to be present but does not authenticate or independently correlate them. CiAi must join those fields against independently retrieved provider workflow evidence and the immutable Gauntlet report before treating evidence as accepted. The candidate digest is SHA-256 over the canonical camelCase JSON serialization of the exact `DependencyCandidateIdentity` record. Provider workflow attempts and Gauntlet campaign attempts are distinct identities.
- Attempt identity and snapshot version.

A mutable branch name is a locator, never candidate identity. A stage result is stale when any required source, artifact, profile, attempt, or graph identity no longer matches the pipeline snapshot. The stage-level `Required` flag controls whether that stage contributes directly to the aggregate gate; it does not soften or remove any declared dependency edge. An optional upstream stage must still pass before a downstream stage that declares it can start. Snapshot digests use `DependencyGraphSnapshotIntegrity.SerializeCanonical`: camelCase `System.Text.Json`, no indentation, declaration-order object properties, numeric enum values, ordinally sorted stage arrays, and ordinally sorted upstream IDs. SHA-256 of those UTF-8 bytes is represented as `sha256:` plus 64 lowercase hexadecimal characters. The digest detects mutation but is not an issuer signature. This graph-snapshot digest format is the initial schema-version-1 deterministic wire serialization; it is **not RFC 8785 JSON Canonicalization Scheme (JCS)**. The schema version identifies the graph contract, while this serializer's exact byte rules are defined by `DependencyGraphSnapshotIntegrity.SerializeCanonical` and its tests. RFC 8785 canonicalization is separately used by the host-receipt signature payload path in `Gauntlet.Security`, where the signature-excluded receipt JSON is canonicalized before domain-separated signing. The RFC 8785 test project validates official JCS vectors and the receipt-signature path; those tests do not convert the graph snapshot serializer into JCS.

### Schema-v1 resource bounds

The graph contract rejects oversized input before canonical digest serialization, sorting, or DAG evaluation. These are fixed schema-v1 ceilings:

| Resource | Limit |
|---|---:|
| Stages per snapshot | 256 |
| Total declared dependency edges | 4,096 |
| Stage, attempt, repository, package, profile, provider, run, digest, and other identifier fields | 256 characters each |
| Evidence artifact reference | 2,048 characters |
| Canonical serialized snapshot | 2 MiB UTF-8 |
| Validation diagnostics returned | 64 |

The stage and edge counts are checked before graph traversal. Identifier/reference lengths are checked before serialization. Canonical byte size is checked before hashing. Validation stops accumulating diagnostics at the fixed cap and appends an explicit omission marker; it never silently truncates graph content or treats a resource-limit rejection as a valid partial graph. A caller must enforce a raw transport/body byte limit and JSON parser depth limit **before deserialization** as well; these in-memory contract limits do not replace parser-level protection. The dependency-machine preview CLI enforces a 2 MiB input-file ceiling, JSON depth 32, and duplicate decoded-property rejection before mapping the fixture into the graph contract. CiAi and any future production provider adapter must independently enforce equivalent transport/parser limits at their own trust boundary.

Changing these ceilings is a schema/compatibility decision, not an operational knob. A limit rejection is invalid input, never a partially accepted graph. The candidate-identity digest path applies the same identifier-field ceiling to its standalone record.

### Stage states

| State | Meaning | Machine behavior |
|---|---|---|
| Not yet run | Eligible, but no campaign attempt has started | Knight waits at stage entrance; mechanism idle |
| Running | A current attempt is in progress | Stage operates; knight approaches or enters the mechanism |
| Passed | Required evidence for this exact candidate is validated and policy passed | Mechanism safely releases the knight |
| Failed | A validated campaign or required gate failed | Stage-specific consequence; descendants become blocked |
| Blocked | One or more declared upstream prerequisites did not pass | Gate locks; knight waits before the stage |
| Incomplete | Required evidence is missing or the attempt did not complete | Mechanism pauses; never show success |
| Invalid | Evidence is malformed, inconsistent, or mismatched | Warning state; do not animate a pass/fail outcome |
| Untrusted | Provider, signature, receipt, or trust chain is not accepted | Locked stage with explicit trust warning |

Not-yet-run is distinct from blocked: the former is eligible and waiting for scheduling; the latter is ineligible because an upstream prerequisite is unsatisfied. A stage is not passed merely because its build succeeded. It must satisfy the declared Gauntlet campaign and independent CiAi evidence validation.

### Dependency scheduling

- CiAi consumes an explicit directed acyclic graph (DAG); display order is not dependency order.
- Independent branches may run in parallel.
- A join stage becomes eligible only when every declared incoming dependency has passed. Every declared edge is a hard scheduling prerequisite, even when its upstream stage is optional for aggregate gate participation.
- A failed stage blocks its descendants, but does not retroactively fail unrelated branches.
- A retry is a new attempt with its own immutable evidence. Never overwrite an earlier failed report with a later pass.
- The graph snapshot and digest are pinned to the pipeline attempt. A graph edit creates a new snapshot; it cannot silently rewrite an existing run.
- Dependency artifacts are pinned by digest. Downstream builds cannot consume a moving branch/package version while the dependency gate is unresolved.

## Mechanical language

Stage-to-apparatus assignment is stable by stage identity, not random and not dependent on current status. Status changes choreography, not which machine component represents the dependency.

| Apparatus archetype | Possible stage role | Failure presentation |
|---|---|---|
| Pendulum axe | Foundational/core dependency | Knight knocked back; shield or helmet tumbles |
| Rotating drum / gear | Runtime or serialization dependency | Knight spun off course |
| Swinging hammer | UI/framework adapter dependency | Knight struck sideways |
| Pressure plate / crusher | Integration or resource-boundary dependency | Knight briefly flattened into a harmless stylized silhouette |
| Trap floor / pit | Test/compatibility dependency | Floor opens; knight drops to a lower recovery path |
| Locked portcullis | Blocked downstream stage | Knight waits; no false failure animation |
| Final drawbridge / bell | Aggregate pipeline completion | Opens only when all required stages have accepted evidence |

These are expressive metaphors, not literal descriptions of defects. The linked report supplies the actual failed probe, expected/observed behavior, severity, and provenance.

## Badge composition

The compact badge should show overall pipeline state, knight position/progress, stable stage names or concise labels, stage-level status, exact pipeline attempt/snapshot identity, and a link to the detailed report.

For large graphs, group stages by dependency tier or named subsystem. Keep a textual stage list available so the badge remains understandable without animation or color.

Overall state is an aggregation, not a replacement for stage states:
- Failed if a required stage has a validated blocking failure.
- Blocked if no blocking failure is established but a required prerequisite is not passed.
- Incomplete, invalid, or untrusted when evidence quality prevents a verdict.
- Passed only when every required stage is passed for the same graph snapshot and compatible pipeline attempt.
- Not yet run when the pipeline has not started.

The initial version-1 projection contract binds pipeline-attempt and stage-attempt identities to accepted evidence. It is the first contract shape for this model; there is no earlier released schema to preserve. The version-1 projection uses this deterministic precedence when required stages have simultaneous states: **Invalid → Untrusted → Incomplete → Failed → Blocked → Running → Not yet run → Passed**. Evidence-quality states outrank operational outcomes, so a red failure cannot disguise invalid or untrusted evidence. Unknown enum values, malformed digests, duplicate/missing graph identities, and cycles fail closed as Invalid.

## Animation and accessibility

- Use GUI semantic scene construction and GUI.SVG; preserve reproducible rendering.
- Status-to-scene mapping must be deterministic and covered by tests.
- Use declarative local SVG/CSS animation only; no scripts, remote resources, polling, or embedded execution.
- Provide reduced-motion and static alternatives.
- Accessible descriptions state actual status and stage names, not just color or motion.
- Failure choreography is a theatrical replay of a recorded result, not an active exploit attempt.
- Never animate an untrusted or invalid result as though it were a confirmed failure or success.

## Implementation sequence

1. **Implemented in PR #8:** initial version-1 graph/stage contracts, candidate/evidence-bundle identity checks, recomputed `CandidateIdentityDigest` binding to the exact containing candidate, distinct provider/Gauntlet run-attempt identity checks, and exact pipeline/stage-attempt evidence binding, canonical snapshot digest verification, DAG validation, deterministic topological order, prerequisite eligibility, and fail-closed aggregate projection.
2. Continue expanding tests for retries, stale graph snapshots, and mixed-state precedence. Current tests cover DAG ordering, cycles, missing/duplicate nodes, malformed evidence, candidate-identity mismatch/missing-binding rejection, evidence-bundle binding, provider/Gauntlet attempt completeness, pipeline/stage-attempt mismatch and replay rejection, joins, independent branches, premature starts, optional-only graph rejection, and snapshot tamper detection.
3. **Implemented in PR #8:** deterministic tier/row layout and a snapshot-driven multi-stage GUI.SVG storyboard with dependency tracks, distinct mechanical archetypes, stage labels, a single knight marker, a knocked-down pose only for a validated campaign failure, explicit non-failure captions for incomplete/invalid/untrusted evidence, an aggregate gate, and preview-only fixtures for failed, passed, incomplete, invalid, and untrusted states.
4. **Implemented in PR #8:** declarative per-stage pendulum, gear, crusher, and trap choreography; knight advance/celebration/validated-failure motion; helmet scatter only for a validated campaign failure; and a `prefers-reduced-motion` static fallback. The CI render check also reverses stage and upstream input order and requires byte-identical SVG output.
5. Connect a read-only CiAi projection only after CiAi independently validates each stage's source/artifact, required workflow run and attempt, tested checkout SHA, workflow definition and job-log evidence, Gauntlet profile/report, and host receipt/provider trust. The evidence bundle digest/reference must point to that validated bundle.
6. Enable downstream scheduling only through CiAi's separately tested policy gates; never from badge output.

## Explicit non-goals

- The badge does not become a scheduler or evidence authority.
- Gauntlet's trusted in-process probe runner does not execute candidate-controlled code.
- A high aggregate score cannot hide a failed required invariant or required dependency.
- No package publication, release, merge, deployment, protected-branch mutation, or branch deletion is authorized by this design.
