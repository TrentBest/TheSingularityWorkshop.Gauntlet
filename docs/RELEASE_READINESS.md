# Gauntlet Release Readiness Checklist

**Purpose:** This is the living, repository-owned checklist for deciding whether Gauntlet is ready to be presented for the owner's final review and explicit authorization to publish. Keep this file current as implementation and evidence change.

**Current release state:** `NOT READY`  
**Final owner review:** `NOT REQUESTED`  
**Publication authorization:** `NOT GRANTED`  
**Last reviewed:** 2026-12-09

> [!IMPORTANT]
> Completing this checklist does not authorize a merge, NuGet publication, GitHub release, deployment, or any other privileged action. The owner must review the exact release candidate and explicitly authorize publication. No automation, passing test, badge, score, or agent may infer that authorization.

## Current readiness snapshot — 2026-12-09

**Engineering progress:** The .NET 10 core/security contracts, strict version-1 host-receipt wire contract, bounded RFC 8785 signature-payload builder, ES256 verifier, and immutable process-local trust snapshot remain implemented. Draft PR #8 adds the initial schema-v1 dependency graph contract, deterministic evaluator, canonical snapshot integrity digest, exact candidate-identity digest binding, distinct provider-workflow and Gauntlet-campaign run/attempt identities, and read-only projection. The evaluator checks local candidate/pipeline/stage bindings and requires provider/report identity fields; it does not authenticate or independently correlate external provider evidence. CiAi must perform that independent join. The Pages cockpit links the Workshop front door, StoryBuilder Archive, and CiAi, removes stale hard-coded telemetry, and exposes exact Pages artifact provenance. Its five-beat silent arrival supports Skip/Replay, keyboard progression, and reduced-motion handling. The executable browser experiment and full exploration-mode handoff remain planned, so the destination is still a prototype/partial experience. The schema-v1 graph serializer is deterministic but is not RFC 8785 JCS. The dependency-machine PR branch now also defines explicit schema-v1 resource ceilings (256 stages, 4,096 edges, 256-character identifier fields, 2,048-character evidence references, 2 MiB canonical snapshot, and 64 diagnostics), with preflight rejection and boundary tests; fresh validation of this hardening head is pending. The production CiAi/Gauntlet provider adapter and candidate-execution host remain unimplemented.

**Repository hygiene:** The current branch inventory is exactly `development`, `master`, and `feature/dependency-machine-integration`. Obsolete draft PRs #3 and #5 were closed without merging, and their feature branches were deleted. PR #8 remains open and draft against `development`; its feature branch is the sole noncanonical ref. The current-head Sith Policy run [#47759688913](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/47759688913) failed because that one temporary PR branch exists alongside the two canonical branches. The canonical pair is therefore not yet restored. The feature branch remains owner-controlled; no branch deletion, merge, release, package publication, or Pages deployment was performed.

**Branch ancestry / integration readiness:** `development` remains at `de61de23fdd6b6187581a3823c6a6c2fd693544b`; the PR feature branch is at `c89cc11a36b87c0a20b919f0f579e45eb5db093e`. The feature branch is 113 commits ahead and 5 behind `development` (merge base `c8f479fc41fd5678e1086d7a72256bb84998f247`). The five intervening development commits are documentation-only updates to `README.md` and `docs/RELEASE_READINESS.md`; the PR branch README has now been reconciled against the current development README and augmented with the dependency-machine status. The PR still reports a dirty/non-mergeable state. No rebase, cherry-pick, merge, or branch cleanup was performed; reconcile the remaining readiness-document/history delta before any merge decision.

**Exact-head validation:** The latest completed implementation checkpoint, `64d7a9889a30c23480ef6427f43caf510c1ef87b`, completed all four pull-request checks successfully. The resource-hardening implementation checkpoint is `2976760a22499104190d597bdf5dd5c3a510894d`; its boundary-test checkpoint is `1915839cf19bc65fd81530e40e155000b7d4648a`. No Core, GUI.SVG, Pages, or SURPS run has been returned for those hardening commits, so the new tests remain unverified by CI. The completed implementation-checkpoint results are:

- Core contracts [#47753248781](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/47753248781) — **success**.
- GUI.SVG badge contracts [#47753248719](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/47753248719) — **success**, including dependency-machine renderer build, all five preview-state renders, fixture verification, and reordered-graph deterministic-output comparison.
- Pages [#47753249079](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/47753249079) — **success**; static site build, exact-source artifact assembly, and CiAi repository/progress contract validation passed. The deploy job was **skipped**.
- SURPS Enrollment [#47753248769](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/47753248769) — **success**.

The latest Sith Policy push run [#48258012460](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/48258012460) **failed** because the active feature branch remains alongside `development` and `master`; the exact-two-branch rule is working as designed. These results validate only the recorded implementation checkpoint above. Fresh Core, GUI.SVG, Pages, and SURPS checks for the resource-hardening changes remain outstanding. The Pages workflow produced and validated an artifact at the implementation checkpoint; no deployment was dispatched and no live deployment is claimed.

**Remaining release blockers:** Candidate-controlled execution remains disabled pending a production strong-isolation host and independent OS-level qualification, authenticated host receipts and durable replay protection, provider onboarding and the production CiAi/Gauntlet evidence adapter, adversarial qualification, first-release scope/API/package review, SBOM and clean consumer-install evidence, exact-candidate release dossier, and final owner review/explicit publication authorization. The current PR work is not a release candidate and does not change the repository's `NOT READY` release state.

## Historical readiness snapshot — 2026-11-23 (superseded)

**Engineering progress:** The .NET 10 core, strict version-1 receipt JSON contract, bounded RFC 8785 signature-payload builder, ES256 verifier, and immutable process-local trust snapshot remain implemented. The test-only JCS integration passes all six official RFC 8785 JSON vectors, all 23 Appendix B finite-number vectors, and the end-to-end ES256 verification path. The latest recorded `development` verification for the SURPS CORE Spying metadata fixture reports 79/79 core/security tests and 47/47 JCS integration tests passed in [core workflow #298](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45093816022); the [GUI.SVG badge workflow #314](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45093816039) also passed, and the dependency audit reported no vulnerable packages. `development` remains the active working line; `master` remains unchanged at `0dda74197b4f7fc3f547dc369737227beb6c22d2`.

**Repository hygiene is currently non-compliant:** four branches exist: `master`, `development`, `feature/dependency-machine-badge` (open draft PR #5; 85 commits ahead and 20 behind `development`), and `feature/warlords-campaign-adapter` (open draft PR #3; 24 commits ahead and 20 behind `development`). Sith's two-branch policy is therefore not satisfied. Both feature branches contain active, distinct PR work and are **not** marked safe to delete. Their histories were compared against `development` at `6c6a64b2e896a0c7cca368dee4ca7d410451a266`: PR #5 was 85 commits ahead / 20 behind, and PR #3 was 24 ahead / 20 behind. Both share merge base `19c6f8290b934cfdfcbf2978b8eac87446cc8e9e`.. Do not merge or delete either branch until the distinct work is reconciled and exact-head verification is complete. Review and consolidate branch cleanup in one batch only after the work is safely integrated or explicitly abandoned; no branch has been deleted.

**Latest feature-branch verification (2026-11-23):** PR #5 head `a1d1797202043a192e204056891b9690158fc8a7` has a passing GUI.SVG badge workflow [#315](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45093669862). Its earlier core workflow [#299](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45093669766) failed one assertion (105 passed, 1 failed) in `SurpsConformanceProfileTests.Core_spying_profile_pins_opt_in_rulebook_lod_scope_and_offline_procedure`. **Root cause is now established:** the job log shows `actions/checkout` checked out `refs/remotes/pull/5/merge`, not the PR head tree. The synthetic merge commit was `8ca8e60b539178dfa602b30f432fb78f9b766070`, whose first parent was `7f95f0b0ff7340f8d9fafb7dafddd7028cf2a476`. The fixture was inherited from that base tree (blob `f271881146647e3b2972cf3cdc68e871e557f9d7`) and stored `profileDigest` `sha256:960b52441adce7b1188bf31fdd55ccd4c565a7e1ad50995dc957cad560fcf9d8`; the test recomputed `sha256:3c190c158200351c62f40ad608b95d8237056d7409176de99b95ac650c4bce34`. The fixture's other content is unchanged. PR #5's own head tree does not contain this fixture or its test; they are inherited from the base. The later `development` commits [108dd8e](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/commit/108dd8ee5c80a03fa78feccde2efa28c5cd6e139) (make the assertion report the computed digest) and [0930d97](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/commit/0930d97b67fcc27410616ba0838d263e23893126) (correct the fixture's pinned digest from `960b…` to `3c190c…`) explicitly document and fix the defect. The current `development` fixture blob is `e37f0e4d2467537d60d143b358d37315f9871f8e`. Exact current-head verification [core workflow #45113722161](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45113722161) passed 79/79 core tests, 47/47 JCS tests, locked restore, and the dependency audit (no vulnerable packages). Thus the failure is a stale fixture value in the earlier merge-base snapshot, not a digest algorithm discrepancy; do not change the corrected `3c190c…` digest. PR #5's earlier check is historical and should be re-evaluated against a refreshed merge ref before its status is treated as current. PR #3 head `c66334065789710e757e90db4c77903395322d6e` has passing exact-head core [#226](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44965882622) and badge [#242](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44965882627) workflows. These feature-branch results do not change the release state or qualify candidate execution.

**Remaining release blockers:**

- The MackySoft canonicalizer remains test-only until shipped binary/source parity and full license/notice review are complete.
- The immutable trust snapshot is not a production trust-store service; durable key distribution, audit, rotation/revocation operations, and replay persistence remain open.
- No disposable VM/strong-isolation host adapter or OS-level adversarial qualification exists. Candidate-controlled code remains disabled.
- CiAi's read-only evidence-provider integration and independent validation contract are not implemented.
- First-release scope, public API/package metadata, SBOM, clean consumer install, package inspection, and exact-candidate release dossier remain open.
- Final owner review and explicit publication authorization have not been requested or granted.

This is deliberately **NOT READY**. Passing unit/integration tests and badges do not waive the open gates above.

## How to use this checklist

- Keep this file on `development` as the working source of truth.
- Mark an item `[x]` only when the implementation exists **and** the stated evidence has been inspected. A design document or intended workflow is not implementation evidence.
- For every completed engineering gate, add links to the exact commit, workflow run, test report, artifact, or other durable evidence in the evidence register below.
- If evidence becomes stale because the relevant code, dependencies, workflow, profile, or policy changes, reopen the affected item.
- Use `[~]` only for work actively in progress; use `[!]` for blocked or explicitly deferred items. Explain why.
- Do not collapse incomplete, blocked, invalid, or untrusted evidence into a pass.
- The release candidate is an immutable commit and package artifact. Re-run applicable gates against that exact candidate; do not rely on a branch name or a prior run.
- Keep the repository branch policy at exactly `master` and `development`. Do not delete branches as part of this checklist without explicit authorization.

## Gate 0 — Scope, ownership, and release boundary

- [x] Repository purpose and non-goals are documented.
- [x] Gauntlet, CI host, CiAi, HeadlessAi, FSM_Execution, FSM_COS, and GUI.SVG ownership boundaries are documented.
- [x] Gauntlet is an evidence provider; CiAi independently validates evidence and owns final gate policy.
- [x] A Gauntlet pass, score, report, or badge cannot authorize merge, publication, release, or deployment.
- [ ] Confirm the intended first public release scope: core contracts/evaluator only, or also a qualified execution/provider capability. Record explicit exclusions.
- [ ] Confirm supported consumer/runtime target frameworks and compatibility policy for the first stable package.
- [ ] Confirm public API namespace, package identity, semantic-versioning policy, and whether the first public version is stable or prerelease.
- [ ] Confirm ownership and maintenance expectations for campaign profiles, probe packs, and host adapters.

**Exit condition:** The public surface and what the release does *not* claim are unambiguous.

## Gate 1 — Core contracts and deterministic evaluation

- [x] Versioned campaign, profile, finding, assertion, run, and report contracts exist.
- [x] Candidate and profile identity are checked exactly; mutable branch labels are not accepted as identity.
- [x] Required-probe completeness and assertion consistency are evaluated.
- [x] Weighted score is separate from verdict; incomplete campaigns do not receive a passing score.
- [x] Blocking severity and required-invariant failures override aggregate score.
- [x] Comparable history cohorts, averages, deltas, survived/failed/incomplete counts are implemented.
- [x] Canonical report digest sealing and integrity verification exist.
- [ ] Review every public contract for nullability, invalid enum values, collection bounds, duplicate identities, overflow, and version evolution.
- [ ] Add or confirm adversarial/property-based tests for evaluator invariants, malformed reports, profile drift, and score edge cases.
- [ ] Confirm deterministic results across repeated runs and supported runtime/platform combinations.
- [ ] Document report schema compatibility and forward/backward compatibility behavior.
- [ ] Decide and document whether report digest canonicalization is cryptographic JCS or a separate explicitly versioned deterministic encoding; do not conflate the two.

**Exit condition:** Core evaluation is deterministic, fully specified, adversarially tested, and cannot turn missing or contradictory evidence into a pass.

## Gate 2 — Probe model and execution safety

- [x] Gauntlet-owned probe interface and sequential in-process runner exist.
- [x] Runner validates profile membership/version, duplicate probe IDs, assertion bounds, cancellation, and cooperative elapsed duration.
- [x] Harmless vulnerable fixture demonstrates a reproducible high-severity finding and failed campaign.
- [x] Documentation explicitly states that the in-process runner is not a sandbox and does not execute candidate-supplied code.
- [ ] Complete probe contract review: stable identity/version, threat category, scope, preconditions, expected invariants, deterministic seed/replay identity, bounded diagnostics, cleanup, and severity semantics.
- [ ] Add runner tests for duplicate/unknown probes, malformed observations, exceptions, cancellation races, time-boundary behavior, overflow, and deterministic replay.
- [ ] Ensure non-cooperative probe behavior cannot be misrepresented as hard-preempted or safely isolated.
- [ ] Define trusted-probe distribution and provenance; never load arbitrary probe implementations from a candidate.
- [ ] Define regression-fixture lifecycle, ownership, minimization, retention, and replay policy.
- [ ] Define probe pack/profile signing or another immutable trust mechanism before accepting externally supplied profiles.
- [ ] Ensure no uncontrolled scanning, destructive actions, credential access, or unrestricted network activity is introduced.

**Exit condition:** Trusted probes are deterministic and bounded within their declared cooperative scope; the product makes no false sandbox claim.

## Gate 3 — Host isolation and candidate-controlled execution

- [x] Host isolation contract documents no credentials, default-deny egress, resource ceilings, fresh environments, lifecycle, attestation, cleanup, and fail-closed behavior.
- [x] Host adapter decision explicitly selects GitHub Actions as orchestration/transport only and a separate disposable VM or equivalent strong boundary for candidate execution.
- [x] Core request/receipt models and structural validator exist, including candidate/profile/run binding, requested/configured/observed controls, artifact counts/bytes/digests, terminal reason, cleanup, and injected signature/replay seams.
- [x] Documentation states that these models are not a host implementation, cryptographic verifier, or proof of OS enforcement.
- [x] Freeze the version-1 host receipt JSON wire DTOs using the Workshop JSON standard (`System.Text.Json`); exact property names, types, required members, explicit nullable fields, case-sensitive names, and unknown-field rejection are defined in `HostReceiptJsonV1.cs`. Semantic request/receipt binding remains in the domain validator.
- [x] Enforce a 1 MiB raw receipt limit, UTF-8 JSON parsing, BOM rejection, strict JSON syntax, and depth limit before schema mapping.
- [x] Reject duplicate decoded property names (including escaped aliases), malformed Unicode scalar strings, unknown fields, unsupported schema versions, unknown enum vocabulary, malformed digests, non-UTC timestamps, and values outside the I-JSON safe-integer range without coercion. The strict parser matrix passed in the .NET 10 CI run; independent JCS conformance remains a separate gate.
- [~] Qualify RFC 8785 JCS with an audited implementation. The MackySoft candidate is test-only, pinned by `packages.lock.json` with SHA-512 content hashes, and restored in locked mode with System.Text.Json 10.0.15. NuGet verifies the package content hash on clean CI restore. Before production acceptance, compare the shipped binary/notices to reviewed source, complete license review, and approve the package for shipping.
- [x] Add independent positive/negative RFC 8785 vectors, including number edge cases, property ordering, duplicate names, Unicode, depth, and signature-excluded projection. The test-only spike passes 46 Gauntlet-owned cases, including all six official RFC 8785 JSON vectors and all 23 Appendix B finite-number vectors, plus the end-to-end signature path. Wire DTO/parser tests separately cover malformed UTF-8, BOM, invalid Unicode, unknown fields/schema/enums, duplicate decoded names, safe-integer bounds, and payload size limits.
- [x] Implement and review the exact signature payload: remove only top-level `signature`, retain `signingKeyId`, canonicalize, UTF-8 encode, prepend the documented domain separator. `HostReceiptSignaturePayloadBuilder` performs this pipeline through an injected canonicalizer and enforces the total byte bound; the test-only adapter exercises it against RFC 8785 vectors.
- [x] Keep the signature-verifier boundary byte-oriented: validation requires non-empty canonical signed bytes and passes the exact signature string, signing key ID, provider, host identity, and caller-supplied UTC verification time to the verifier.
- [x] Fix v1 signature encoding to ES256 (ECDSA P-256/SHA-256), P1363 fixed 64-byte signature, canonical unpadded base64url, and no receipt-controlled algorithm selection.
- [~] Implement provider trust policy: `Gauntlet.Security` verifies ES256 against an injected trust store and enforces key identity, provider/host binding, validity, and revocation. The immutable process-local trust snapshot is implemented; durable trust-store provisioning, authenticated key distribution, rotation/revocation operations, and provider onboarding remain open.
- [ ] Implement durable replay protection with concurrency and retention semantics; test replay across process restarts.
- [ ] Implement a host adapter with fresh one-attempt environments, independently observed controls, watchdog VM termination, and verified cleanup.
- [ ] Prove no credentials, host mounts, control sockets, cloud metadata, sibling jobs, or control-plane access are available to candidate workloads.
- [ ] Prove deny-by-default network egress across DNS, IPv4, IPv6, loopback, and metadata paths; test any explicitly allowed capability separately.
- [ ] Prove CPU, memory, process, wall-clock, disk, output, artifact count/size, and filesystem boundaries at the host/OS layer.
- [ ] Prove process-tree termination, VM destruction, residual-resource checks, quarantine, and cleanup-failure handling.
- [ ] Produce authenticated receipts bound to exact request, artifact, profile, run, attempt, effective controls, observed outcome, and cleanup.
- [ ] Add adversarial host integration tests that attempt to escape or exceed every boundary; tests must observe host-side denial/termination.
- [ ] Ensure candidate-controlled build, test, package, or script execution never occurs in the GitHub Actions orchestration job.
- [ ] Keep candidate execution disabled until every host qualification and receipt-verification item above is complete and independently reviewed.

**Exit condition:** Either (a) candidate execution remains explicitly disabled and the first release scope excludes it, or (b) the host adapter has passed all OS-level adversarial qualification and authenticated receipt tests. A container or unit test alone is not sufficient.

## Gate 4 — CiAi evidence-provider integration

- [x] Architecture documents Gauntlet as a provider and CiAi as independent evidence validator and final gate owner.
- [x] Coordinating CiAi integration issue exists: [CiAi issue #71](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/71).
- [ ] Define the provider contract against CiAi's existing exact-run evidence/feedback lane; avoid a competing authorization ledger or parallel evidence schema.
- [ ] Implement a read-only/advisory provider adapter first.
- [ ] Bind every response to repository, exact candidate SHA, artifact/manifest digest, profile ID/version/digest, Gauntlet version, run ID, attempt, and immutable report identity.
- [ ] CiAi independently verifies report schema, digest, completeness, provider trust, receipt authenticity, freshness, and replay status.
- [ ] Missing, stale, duplicated, mismatched, invalid, or untrusted evidence is non-passing.
- [ ] Model-generated explanations cannot modify findings, score, verdict, trust, or authorization.
- [ ] Add contract/integration tests for forged, replayed, cross-repository, cross-SHA, cross-profile, stale, incomplete, and conflicting provider responses.
- [ ] Demonstrate provider failure does not weaken or bypass existing CiAi gates.
- [ ] Keep Gauntlet advisory until a separately reviewed policy change explicitly makes it required.

**Exit condition:** CiAi can independently validate a Gauntlet report and receipt without trusting Gauntlet's own status assertion.

## Gate 5 — Badge, history, and reporting

- [x] GUI.SVG badge generator uses the real GUI source and renders untested, failed, passed, and blocked fixtures.
- [x] Fixture verifier and badge CI workflow exist.
- [x] Badge documentation states that it is a projection, not authority or proof.
- [ ] Generate production status only from CiAi-validated evidence for the exact candidate SHA.
- [ ] Ensure stale prior-candidate green status can never be shown as the current candidate's status.
- [ ] Link badge/report to exact run, attempt, profile version, candidate SHA, and durable report.
- [ ] Ensure neutral/blocked is used for missing, stale, invalid, incomplete, ambiguous, or untrusted evidence.
- [ ] Verify accessibility, SVG safety, reduced-motion behavior, deterministic output, and safe text escaping.
- [ ] Validate average/delta cohort labels and sample counts; never combine incompatible profile versions.
- [ ] Document report retention, artifact size limits, redaction, access control, and deletion/retention policy.

**Exit condition:** The UI is a truthful, safe, accessible projection of validated evidence and cannot become an alternate authority.

## Gate 6 — Build, tests, security, and repository hygiene

- [x] Core contract test project and GitHub Actions workflow exist.
- [x] Badge and Sith policy workflows exist.
- [x] Workflows use read-only permissions where feasible; badge workflow pins its checkout/setup/upload actions to immutable SHAs.
- [!] Sith policy is currently non-compliant: three branches exist (`master`, `development`, and `feature/dependency-machine-integration`, the sole active draft-PR branch). The branch is not deleted; the owner retains control of branch cleanup after PR #8 is reconciled.
- [ ] Run the complete Release build and test suite from a clean checkout of the exact release-candidate SHA. Core and tests are now targeting .NET 10; validate the full workflow after this migration.
- [x] Run all badge fixture generation and verification from a clean checkout; archive the exact generated artifacts. The .NET 10-only badge workflow builds, renders, verifies, and uploads all four SVG states.
- [ ] Add explicit workflow for formatting/analyzers and fail on warnings selected by policy.
- [ ] Add dependency vulnerability/advisory review and an automated dependency update policy.
- [ ] Review all GitHub Actions permissions, event triggers, third-party actions, token scopes, artifact handling, and untrusted-input interpolation.
- [ ] Review the Sith policy workflow's `contents: write` requirement and ensure its branch/badge mutation behavior is constrained and intentional.
- [ ] Add secret scanning and repository security configuration review; verify no secrets are present in source, logs, artifacts, or test fixtures.
- [ ] Add license inventory/notices and third-party attribution for all shipped dependencies and copied source.
- [ ] Add SBOM generation and archive it with the release evidence.
- [ ] Run package/API compatibility checks and inspect the produced NuGet package contents.
- [ ] Verify package metadata: ID, version, authors/owners, description, project/repository URLs, license expression/file, README, tags, icon, symbols, and release notes.
- [ ] Verify deterministic/reproducible package build where feasible and record package SHA-256.
- [ ] Verify clean install and consumer smoke test from a temporary project using the produced package; do not publish to public NuGet for this test.
- [ ] Verify no accidental dependency on GUI, FSM_COS, FSM_REST, FSM_Serialization, or other optional Workshop components is introduced into the core package.
- [ ] Confirm exactly two repository branches: `development` and `master`; inspect tags and working tree/release artifacts for unintended changes.
- [ ] Confirm all documentation links, examples, commands, and advertised capabilities match the code.

**Exit condition:** A clean, exact-SHA build/test/package pipeline passes; dependency, workflow, security, license, and package contents have been reviewed.

## Gate 7 — Documentation and developer experience

- [x] README describes purpose, boundaries, architecture, initial implementation, and safety caveats.
- [x] README links directly to this living release checklist and displays the current not-ready state.
- [x] Architecture, run contract, development, badge, autonomous pipeline, host isolation, host adapter, JCS assessment, [version-1 receipt wire contract](RECEIPT_WIRE_V1.md), and [ES256 host signature profile](HOST_SIGNATURE_PROFILE.md) documents exist.
- [x] Ensure README links to this checklist and clearly displays current release readiness state.
- [ ] Document installation and a minimal consumer example for the actual first release surface.
- [ ] Document how to define/version a profile and probe, execute an allowed campaign, inspect findings, and replay a regression.
- [ ] Document all statuses and terminal outcomes, including what is explicitly not a pass.
- [ ] Document report schema, digest, canonicalization, trust, and receipt semantics without claiming unfinished capabilities.
- [ ] Document how to run every test and verification locally from a clean clone.
- [ ] Ensure all samples are safe, deterministic, and do not execute candidate-controlled code.
- [ ] Add a changelog/release notes entry for the exact release candidate.
- [ ] Perform a documentation-only read-through for contradictory or overstated claims.

**Exit condition:** A new developer can understand the actual supported surface, run safe examples, and interpret evidence without relying on undocumented assumptions.

## Gate 8 — Release candidate and final owner review

- [ ] All applicable gates above are complete, with no unresolved critical/high security issue or unexplained blocked item.
- [ ] Release scope explicitly excludes every unfinished capability; no unfinished host execution or CiAi integration is implied as production-ready.
- [ ] Freeze the candidate commit SHA on `development`; record exact source state and confirm clean branch policy.
- [ ] Run all required workflows against that exact SHA and capture successful run URLs and artifact IDs.
- [ ] Build the package locally/privately from that exact SHA; inspect contents and verify package SHA-256.
- [ ] Complete dependency, license, security, SBOM, API compatibility, and consumer smoke-test evidence for that exact artifact.
- [ ] Prepare a release dossier: scope, known limitations, API/package changes, test matrix, workflow evidence, SBOM, dependency/license review, artifact digest, and rollback/revocation plan.
- [ ] Verify `master` remains the last released state and is not advanced as part of preparation.
- [ ] Present the exact candidate SHA, package ID/version, artifact digest, release notes, all gate results, unresolved risks, and proposed publication action to the owner.
- [ ] Obtain the owner's explicit final review and approval for the exact package/version/artifact.
- [ ] After approval only: perform the separately authorized merge/release/publication steps, then verify the published package and record its immutable URL and digest.
- [ ] Align `master` with the approved released state only after the authorized release procedure is complete.

**Exit condition:** The owner has reviewed and explicitly approved the exact release artifact. Until then, status remains `NOT AUTHORIZED TO PUBLISH`.

## Evidence register

Add one row per material gate result. Prefer immutable commit SHAs and workflow run URLs over branch names or screenshots.

| Date (UTC) | Gate / item | Result | Commit SHA | Evidence |
| 2026-12-09 | Dependency graph resource hardening | Implemented on draft PR branch; exact/over-limit tests authored; fresh CI pending | `1915839cf19bc65fd81530e40e155000b7d4648a` | [PR #8](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/pull/8) · [Gauntlet issue #4](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/4#issuecomment-7544483718) · [StoryBuilder coordination](https://github.com/TrentBest/StoryBuilder/issues/18#issuecomment-7544528549) |
| 2026-12-09 | Dependency graph resource hardening | Implemented on draft PR branch; boundary tests authored; fresh CI pending | `1915839cf19bc65fd81530e40e155000b7d4648a` (boundary-test checkpoint) | [Gauntlet issue #4 hardening record](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/4#issuecomment-7544483718); [StoryBuilder coordination](https://github.com/TrentBest/StoryBuilder/issues/18#issuecomment-7544528549) |
|---|---|---|---|---|
| 2026-11-15 | Core contract baseline | Existing implementation; prior CI evidence recorded | `035e836731d0549ba49ee94f379237bcc0597ce8` (docs-only follow-up) | [Core workflow baseline](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43680994913) — 24 passed, 0 failed, 0 skipped at that recorded run |
| 2026-11-15 | Badge generation and fixtures | Passed at recorded run | `035e836731d0549ba49ee94f379237bcc0597ce8` | [Badge workflow baseline](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43680994906) |
| 2026-11-15 | Sith branch policy | Passed at recorded run | `035e836731d0549ba49ee94f379237bcc0597ce8` | [Sith policy workflow baseline](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43680994917) |
| 2026-11-15 | RFC 8785 implementation assessment | Research/documentation only; no dependency accepted | `035e836731d0549ba49ee94f379237bcc0597ce8` | [JCS implementation assessment](JCS_IMPLEMENTATION_ASSESSMENT.md) |
| 2026-11-16 | Checklist creation | Added as living release gate; verification still pending | `c70a9bab661eeb019e872eab46149fdfd6a1c2a6` | This file |
| 2026-11-16 | Receipt verifier boundary | Byte-oriented canonical-payload seam and empty-payload rejection added; 49 core tests passed, 0 failed, 0 skipped | `5e2ac13d9e575f3ecd750b2709fd4d755f78d5e7` | [Core workflow](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43812055247); [Host receipt contract](HOST_ISOLATION_CONTRACT.md) |
| 2026-11-16 | Full current development CI | Core, badge, and Sith policy workflows all succeeded on the same commit | `5e2ac13d9e575f3ecd750b2709fd4d755f78d5e7` | [Core](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43812055247) · [Badge](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43812055274) · [Sith](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43812055261) |
| 2026-11-18 | .NET 10 receipt wire contract | 64 core tests passed; strict JSON parser matrix includes duplicate names, unknown fields, malformed UTF-8/Unicode, depth, safe integers, and projection | `341f6177c5a9045590d317f68bf6f66f9274e53e` | [Core CI](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207019131) |
| 2026-11-18 | Test-only RFC 8785 spike | 64 core tests + 15 JCS integration tests passed; resolved System.Text.Json 10.0.15; no vulnerable transitive packages reported | `fb66d098099984282a7ca519385411998a9bad62` | [Core/JCS/dependency audit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207225878); [JCS assessment](JCS_IMPLEMENTATION_ASSESSMENT.md); [wire contract](RECEIPT_WIRE_V1.md) |
| 2026-11-18 | JCS warning cleanup | Added an explicit comment and narrow NU1510 suppression for the intentional System.Text.Json 10.0.15 dependency override; verified no NU1510 warning remains | `4144542f2bd17bdba54cbbdbb9b144d1ce8182e4` | [JCS test project](../tests/Gauntlet.Jcs.Tests/Gauntlet.Jcs.Tests.csproj) |
| 2026-11-18 | Locked JCS dependencies | Generated and committed SHA-512 lock file for the test-only canonicalizer spike; CI restore now uses `--locked-mode` | `2d7542091d275e6aebc4103a58213533cfce0b5f` | [packages.lock.json](../tests/Gauntlet.Jcs.Tests/packages.lock.json); [workflow](../.github/workflows/core.yml) |
| 2026-11-18 | Locked JCS CI verification | 65 core + 15 JCS tests passed; locked restore, dependency pin, vulnerability audit, badge workflow, and Sith policy all passed on the same SHA | `1b37806dda7cec2688d003474a51531acef0f8db` | [Core/JCS locked restore + audit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207866710) · [Badge](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207866568) · [Sith](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207866745) |
| 2026-11-18 | Official JCS vectors | 65 core + 44 JCS tests passed; all six official RFC 8785 JSON vectors and 23 Appendix B finite-number vectors pass | `9c7579efd04b74637def123f9b170c55215528c2` | [Core/JCS CI](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44208233538) · [JCS assessment](JCS_IMPLEMENTATION_ASSESSMENT.md) |
| 2026-11-18 | Strict wire and JCS qualification | 65 core tests + 15 JCS tests passed; System.Text.Json resolved to 10.0.15; no vulnerable transitive packages; core, badge, Sith all passed on same SHA | `4144542f2bd17bdba54cbbdbb9b144d1ce8182e4` | [Core/JCS + dependency audit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207497657) · [Badge](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207497698) · [Sith](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44207497685) |
| 2026-11-23 | SURPS fixture digest drift diagnosis and correction verification | Root cause confirmed: old merge-base fixture pinned `960b…` while recomputation was `3c190c…`; development correction commit `0930d97` changed only the pinned digest; current exact-head core run passed 79 core + 47 JCS tests and dependency audit | `4e6101fb521d140e957677cc2021cc5f14a34a7d` | [Failing historical PR merge run](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45093669766) · [Diagnostic commit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/commit/108dd8ee5c80a03fa78feccde2efa28c5cd6e139) · [Digest correction](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/commit/0930d97b67fcc27410616ba0838d263e23893126) · [Current core verification](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/45113722161) |
| 2026-11-20 | Trusted-key snapshot memory immutability | Defensive copy added for exposed SPKI memory; mutation attempt test confirms callers cannot alter the trust snapshot; 76 core + 47 JCS tests passed, locked restore and vulnerability audit passed, badge and Sith workflows passed | `57592a7ed07bf25cb59609178c7d09791bc22db5` | [Core/JCS + dependency audit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44676389697) · [Badge](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44676389661) · [Sith](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/44676389664) · [Commit](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/commit/57592a7ed07bf25cb59609178c7d09791bc22db5) |
| 2026-11-16 | Badge toolchain drift | Fixed: badge sample now targets net10.0; workflow installs both .NET 8 and 10; all four SVG fixtures built, rendered, verified, and uploaded | `5e2ac13d9e575f3ecd750b2709fd4d755f78d5e7` | [Successful badge workflow](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43812055274); [prior NU1201 failure](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/runs/43811905312) |

## Final approval record

Do not fill this section on the owner's behalf.

- **Approved by:** _pending_
- **Approval date/time (UTC):** _pending_
- **Approved candidate commit SHA:** _pending_
- **Package ID and version:** _pending_
- **Package SHA-256:** _pending_
- **Explicit authorization reference:** _pending_

**Until every field is completed from an explicit owner approval, publication is not authorized.**
