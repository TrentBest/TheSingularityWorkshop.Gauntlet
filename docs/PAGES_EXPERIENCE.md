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
