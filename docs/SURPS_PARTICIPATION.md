# SURPS participation and conformance boundary

**Admission state:** draft declaration on `development`; not yet an active SURPS participant. The SURPS registry remains authoritative for admission.

Gauntlet is a contributor to SURPS enrollment and conformance workflows. It does not own SURPS ontology, CORE rules, book identity, LOD semantics, domain rules, or runtime composition.

## Local declaration

- Machine-readable declaration: [`.surps/participation.json`](../.surps/participation.json)
- Generated README badge: [`docs/assets/badges/surps-participation.svg`](assets/badges/surps-participation.svg), maintained by [`scripts/generate_surps_badge.py`](../scripts/generate_surps_badge.py) and the [SURPS enrollment workflow](../.github/workflows/surps-enrollment.yml).
- Human-readable catalogue: [`docs/books/index.md`](books/index.md)
- Canonical participation standard: [SURPS repository participation](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/repository-participation.md)
- Canonical living-book standard: [SURPS Living Rulebook and Experience Standard](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/living-rulebook-standard.md)
- Central book map: [SURPS Master Rulebook Map](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/rulebook-backlog/index.md)

The local catalogue intentionally contains no owned books. Gauntlet participates by testing selected books and recording evidence; it must not create duplicate book identities or copy domain-owned semantics.

## Ownership and evidence

| Concern | Authority |
|---|---|
| Shared roleplaying ontology, CORE rules, book IDs, LOD, composition | SURPS |
| Domain rules, models, providers, implementation, sourcebooks | Owning domain repository |
| Experience-specific narrative, objectives, lifecycle, presentation | Owning experience repository |
| Campaign profiles, probes, invariant checks, findings, report provenance | Gauntlet |
| Exact CI observation, evidence trust, dependency policy, pipeline gates | CiAi |

A passing Gauntlet campaign is evidence about one exact candidate and profile. It is not a merge, publication, release, deployment, or authorization decision.

## Current SURPS fixture and test entry point

The current first fixture is [SURPS CORE Spying profile v1](SURPS_CONFORMANCE_PROFILE_V1.md), stored at `tests/Gauntlet.Core.Tests/Fixtures/surps-core-spying.profile.json`.

The executable test entry point is `SurpsConformanceProfileTests` in `tests/Gauntlet.Core.Tests/SurpsConformanceProfileTests.cs`. It loads the pinned fixture, checks its digest and explicit selection metadata, and passes the declared profile through the existing deterministic `CampaignEvaluator`. `SurpsConformanceProfileSchemaTests` checks selected structural invariants of the published JSON Schema against the fixture.

Important qualification: these tests do not invoke a general JSON Schema 2020-12 validator. They do not instantiate SURPS/FSM_COS composition, execute domain providers, simulate spying, or prove a digital rule engine. The profile remains fixture-only until the upstream composition and provider contracts are stable.

## Hermit companion-action observation proposal

Hermit's requested first proof fits Gauntlet as an observation-only conformance scenario. It should distinguish five facts:

1. An immutable initial world/participant observation and the actor's declared knowledge scope.
2. A companion's proposed intent, clearly represented as a proposal rather than a world mutation.
3. A host authorization decision, recorded as an observation supplied by the owning host.
4. An owning-domain evaluator result, or an explicit human-GM decision when no digital evaluator exists.
5. A separately supplied authoritative post-action observation, with invariant comparisons and evidence provenance.

The negative case must show that a companion response or narrative statement alone does not change authoritative state. Gauntlet can compare supplied before/after observations and preserve the decision/evaluator provenance; it must not impersonate the host authorization service, mutate the world, or invent a digital adjudicator.

This is a proposed fixture contract, not an implemented adapter. The SURPS profile above remains the current schema and test entry point; it does not yet define the Hermit action-observation wire format. The next implementation should add a separately versioned, closed observation schema and deterministic fixture tests only after the authoritative observation and authorization fields are agreed with Hermit and the owning host. No candidate-supplied code execution or new package dependency is required for that first proof.

## Admission next step

The enrollment request is open in [SURPS issue #16](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/issues/16), using the [SURPS participation issue template](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/.github/ISSUE_TEMPLATE/surps-repository-participation.yml). SURPS must independently verify the manifest and catalogue, then record the exact development-branch file URLs, blob SHAs, verification date, and reviewer in its registry before Gauntlet can be represented as Active.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
