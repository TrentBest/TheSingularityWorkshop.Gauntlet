<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# The Singularity Workshop — Gauntlet

<!-- SURPS:PARTICIPATION:START -->
[![SURPS participation and sourcebooks](docs/assets/badges/surps-participation.svg)](docs/books/index.md)
<!-- SURPS:PARTICIPATION:END -->

[![Pages artifact](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.Gauntlet/pages.yml?branch=development&style=flat-square&logo=githubactions&label=Pages%20artifact)](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/pages.yml)
[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/sith-policy.yml)

**Pages governance:** pushes and pull requests build and validate the proving-ground artifact; publication requires a manual `deploy=true` dispatch on `development`. The artifact includes exact source provenance and CiAi repository/progress declarations. See the [Pages experience contract](docs/PAGES_EXPERIENCE.md).
[![GUI.SVG badge contracts](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/badge.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/badge.yml)
[![Core contracts](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/core.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/actions/workflows/core.yml)

**Release readiness: NOT READY — owner review and explicit publication approval required.**

The authoritative working release checklist is [docs/RELEASE_READINESS.md](docs/RELEASE_READINESS.md). It records implementation gates, required evidence, known blockers, exact-candidate verification, and the final owner approval boundary. Keep it current as work progresses.

**Software should earn its release.** Gauntlet is the Workshop's adversarial proving ground for MicroBundles and Experiences: it challenges a precisely identified candidate with bounded, reproducible probes, records what breaks, and returns evidence that the release pipeline can independently verify.

Gauntlet is not a vulnerability scanner that blindly attacks arbitrary targets, a replacement for ordinary tests, or an authorization service. It is a controlled verification campaign with explicit scope, limits, expected invariants, and replayable results.

## 🟦 01 — What

A candidate enters with an exact source revision and artifact identity. A versioned campaign exercises its declared contracts and adversarial boundaries: malformed and unexpected inputs, invalid lifecycle transitions, serialization edges, dependency mismatches, property-based cases, and regression fixtures.

Every completed run produces a durable report containing its probe inventory, outcomes, findings, severities, score inputs, and provenance. A missing or incomplete required probe is not a pass.

Start with [Gauntlet issue #1](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/1) and the [architecture](docs/ARCHITECTURE.md).

## 🟣 02 — Why

A successful build proves that a particular build completed. A passing unit-test suite proves that its selected assertions passed. Neither alone demonstrates that a candidate has survived a deliberate campaign against malformed inputs, boundary conditions, misuse, and hostile-but-contained data.

Gauntlet makes that challenge explicit and repeatable. It preserves failures as regression evidence and gives developers actionable reports instead of hiding the details behind one green or red check.

The score communicates measured campaign performance; it never overrides a critical finding, a failed required invariant, or missing evidence.

## 🩵 03 — How

```text
Exact candidate + artifact/manifest digest
                 |
                 v
        Versioned campaign profile
                 |
                 v
     Bounded Gauntlet-owned probes (currently in-process)
                 |
                 v
      Findings + invariant outcomes
                 |
                 v
   Provenance-bound, immutable run report
                 |
                 v
       CiAi validates and evaluates
                 |
          +------+------+
          |             |
        Failed         Passed
          |             |
     Repair evidence   Eligible evidence
          |             |
          +------> bounded development loop
```

The ownership boundaries are deliberate:

- **FSM_API** supplies state/context primitives where stateful orchestration needs them.
- **FSM_COS** composes MicroBundles; it does not own the Gauntlet campaign.
- **Gauntlet** owns probes, findings, campaign scoring, and replayable run records.
- **CiAi** independently validates exact-source evidence and evaluates gate policy.
- **HeadlessAi** may assess pinned findings; model output cannot change a verdict or authorize an action.
- **FSM_Execution** coordinates bounded repair work and human handoff.
- **GUI.SVG** generates the animated badge from the same status model; the badge is presentation, not evidence.

### Dependency machine

Draft PR #8 adds a version-1 directed acyclic graph for one pinned pipeline attempt. The contract binds exact candidate identities, provider workflow run/attempts, Gauntlet campaign run/attempts, pipeline/stage attempts, and evidence digests; it validates deterministic topological order, prerequisites, and fail-closed aggregate states. A read-only projection feeds the GUI.SVG chamber. The evaluator checks local structure and bindings, but CiAi must independently authenticate providers and correlate workflow evidence to the immutable Gauntlet report.

The PR branch also defines schema-v1 resource ceilings: 256 stages, 4,096 total edges, 256-character identifier fields, 2,048-character evidence references, 2 MiB canonical UTF-8 snapshots, and 64 validation diagnostics. Stage/edge/identifier limits are checked before canonical serialization and graph traversal; the encoded-byte ceiling is checked after bounded serialization and before hashing. Boundary tests are authored, but fresh CI for the latest branch head is still pending.

The chamber and its fixtures are deterministic teaching previews, not live pipeline telemetry. The dependency-machine implementation remains on this draft PR branch, not on development; it is not merged or deployed. Candidate-controlled execution remains disabled. See the [dependency-machine contract](docs/DEPENDENCY_MACHINE.md), [CiAi evidence handoff](docs/CIAI_EVIDENCE_HANDOFF.md), and [mechanical preview chamber](site/dependency-machine.html).

See [Architecture](docs/ARCHITECTURE.md), [Run Contract](docs/RUN_CONTRACT.md), [SURPS Conformance Profile v1](docs/SURPS_CONFORMANCE_PROFILE_V1.md) ([schema](docs/schemas/surps-conformance-profile-v1.schema.json)), [SURPS participation and Hermit evidence boundary](docs/SURPS_PARTICIPATION.md) ([local catalogue](docs/books/index.md)), [Autonomous Development Pipeline](docs/AUTONOMOUS_DEVELOPMENT_PIPELINE.md), and the [local development guide](docs/DEVELOPMENT.md).

## 🟢 04 — See it in a minute

The deliberately vulnerable but harmless fixture and Gauntlet-owned sequential in-process probe runner are implemented. The fixture demonstrates reproducible findings and a failed campaign; the runner executes only trusted Gauntlet-owned probes and does not execute candidate-supplied code. Its elapsed-time check is cooperative, not a sandbox or hard timeout.

No real MicroBundle or Experience is treated as a candidate-execution target until a host-owned strong-isolation adapter, OS-level resource enforcement, provenance, and cleanup behavior have been independently qualified.

The animated badge uses four truthful presentations:

- **Yellow — untested:** no valid completed campaign exists for this candidate; the apparatus is still.
- **Red — failed:** the exact candidate failed; the knight repeatedly meets the apparatus and is defeated.
- **Green — passed:** the exact candidate passed; the knight crosses the course, celebrates with both hands raised, and loops.
- **Neutral — blocked/unknown:** evidence is stale, invalid, incomplete, or untrusted. Never render this state as green.

See the [Badge Specification](docs/BADGE_SPEC.md).

## 🟪 05 — Build the proving ground

The current `development` line contains versioned campaign/run/finding contracts, deterministic weighted evaluation, comparable history aggregation, report integrity, a sequential in-process probe runner, a harmless vulnerable fixture, strict host-receipt wire contracts, ES256 verification against an injected process-local trust snapshot, and GUI.SVG-backed badge contracts.

**Important execution boundary:** the current probe runner executes only Gauntlet-owned probe implementations in-process. Its elapsed-time check is cooperative; it is not a sandbox, hard timeout, resource boundary, or permission to execute candidate-supplied code. Candidate-controlled execution stays disabled until a host-owned isolation adapter and its independently observed controls are qualified.

The dependency-machine integration is implemented on [draft PR #8](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/pull/8), including deterministic dependency evaluation, candidate-bound evidence projection, the illustrative visitor chamber, and the schema-v1 resource-boundary hardening described above. It remains on its feature branch, not merged or deployed. The production provider handoff and CiAi's independent validation remain separate gates.

Track domain work in [Gauntlet #1](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/1), the coordinated [CiAi integration issue #71](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/71), and [StoryBuilder's shared-universe coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21). Release completion is governed by the [living release checklist](docs/RELEASE_READINESS.md).
---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
