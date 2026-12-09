# Gauntlet Pages experience

**Purpose:** present Gauntlet as the Workshop's adversarial proving ground: a place where bounded claims are challenged, failures are classified, and findings remain tied to exact source revisions and reproducible evidence.

## Authority and evidence

Gauntlet owns its trial/evaluation semantics, adversarial findings, scoring, and evidence interpretation. CiAi owns CI observation, repository policy, and the reusable Pages deployment boundary. A passing Gauntlet Pages artifact is not a successful adversarial trial, and a successful CI run is not automatically authorization to publish or release.

The visitor experience must distinguish:
- a trial definition from an executed trial;
- a simulated/illustrative result from a source-backed evaluation;
- a build artifact from domain evidence;
- an exact source revision from a later revision;
- a verified finding from a proposed test.

## Shared Workshop destination

**One-sentence role:** Gauntlet is the Workshop's adversarial proving ground: it challenges declared behavior with bounded trials and returns reproducible findings, while CiAi independently validates evidence and owns pipeline policy.

StoryBuilder owns the shared narrative canon, chronology, and visitor continuity. Gauntlet owns its domain explanation, trial/evaluation semantics, site implementation, and technical evidence. The public passage is intentionally navigational: a StoryBuilder link does not create a runtime dependency, package relationship, shared data store, or tested integration.

The visitor route follows StoryBuilder's canonical coordination map: Workshop front door → StoryBuilder Archive → domain destinations → Gauntlet proving grounds → CiAi evidence/governance layer → return to the Workshop. Gauntlet's pages provide contextual links to the Workshop front door, StoryBuilder Archive, CiAi, and the repository's own engineering ledger.

The current experience is a responsive proving-ground cockpit with an illustrative chamber and a dedicated dependency-machine chamber. A five-beat silent arrival (Arrival, Identity, Challenge, Evidence, Handoff) is implemented with Skip / Explore now, Replay, keyboard progression, reduced-motion handling, and no autoplay audio. The dependency-machine topology now supports accessible keyboard/click stage inspection: selecting a node reveals its role, declared upstream stages, candidate repository identity, and the rule governing its join. The default no-script view retains the complete static topology and its labels. The topology and rendered state fixtures are deterministic teaching previews, not live telemetry or production pipeline evidence. A live browser experiment and a full exploration-mode handoff remain planned; the current experience is therefore a **prototype/partial destination**, not a completed proving system.

Coordination references: [StoryBuilder shared Workshop issue #21](https://github.com/TrentBest/StoryBuilder/issues/21), [Ecosystem Narrative Charter](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ECOSYSTEM_NARRATIVE_CHARTER.md), [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md), and [Gauntlet Pages workstream #7](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/7).

## Build and publication

- Pushes and pull requests targeting `development` validate the static `site/` experience.
- The Pages artifact is assembled separately and includes exact `build.json` provenance plus the CiAi repository/progress declarations.
- CiAi validates the repository manifest and weighted progress declaration.
- Publication requires a manual `workflow_dispatch` on `development` with explicit `deploy=true`.
- The deploy job calls CiAi's reusable workflow pinned to `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.

The build job does not receive deployment permissions. The reusable deployer is the only publication boundary.

## CiAi declarations

The manifest records CiAi as a build/deployment dependency. No additional package dependency is declared without a source-backed package relationship. Workstream completion remains unassessed until the relevant exact-revision evidence has been reviewed.

## Local verification

```sh
python scripts/validate_pages.py
```

The Pages artifact build validates the visitor site. It does not assert that every listed trial has executed or that every result is a verified domain finding.
