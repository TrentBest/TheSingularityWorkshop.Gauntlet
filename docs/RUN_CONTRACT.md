# Gauntlet Run Contract

**Status:** The version-1 C# domain model and deterministic evaluator are implemented. The externally interoperable JSON wire schema and cross-runtime digest algorithm are **not yet frozen**; this document describes the current model without implying that an independent consumer can already deserialize and recompute every field from a published wire contract.

## Identity

Every `RunReport` identifies the exact candidate and campaign attempt:

| Field | Meaning |
|---|---|
| `schemaVersion` | Run-report schema version; the current domain model accepts version 1 |
| `candidate.repository` | Canonical owner/repository identity |
| `candidate.commitSha` | Full immutable source commit SHA |
| `candidate.artifactDigest` | Digest of the exact candidate artifact |
| `candidate.manifestDigest` | Optional MicroBundle/Experience manifest digest |
| `gauntletVersion` | Runner implementation version |
| `profileId` / `profileVersion` / `profileDigest` | Exact campaign profile identity |
| `environmentId` | Runner environment identity |
| `runId` / `attempt` | Campaign identity and one-based attempt number |
| `startedAt` / `completedAt` | Start and optional completion timestamps |
| `campaignState` | Execution lifecycle state |
| `probeResults` | Observed probe results and findings |
| `reportDigest` | Deterministic integrity digest over report content, excluding this field |

A branch name is descriptive metadata only. It never replaces `candidate.commitSha`. A retry is a distinct attempt; do not overwrite an earlier report.

## Lifecycle and evaluation are separate

The report's `CampaignState` describes execution lifecycle:

- `Running`: campaign is still executing.
- `Completed`: campaign execution reached its terminal completed state.
- `Cancelled`: campaign was explicitly cancelled.
- `TimedOut`: a declared execution limit was reached.

The evaluator's `GateStatus` is a separate result:

- `Passed`: all required probes completed and no blocking finding exists.
- `Failed`: a required invariant failed or a blocking finding exists.
- `Incomplete`: required evidence did not reach a valid completed state.
- `Invalid`: report, profile, identity, or probe data is malformed.
- `Untrusted`: an external consumer has not established provider trust; this is an external trust state, not proof supplied by the report itself.

A completed campaign is not automatically a pass. A high score cannot override a failed required invariant or blocking finding. Incomplete, cancelled, timed-out, invalid, and untrusted evidence cannot satisfy a required gate.

## Probe inventory and results

The trusted `CampaignProfile` defines the probe inventory. Each `ProbeDefinition` contains a stable probe ID, version, required/optional flag, and weight. The profile also defines profile-level blocking severities; High, Critical, and Unknown findings always block.

Each current `ProbeResult` contains:

- `probeId` and `probeVersion`;
- `outcome`: Passed, Failed, Skipped, Error, or TimedOut;
- `passedAssertions` and `totalAssertions`;
- `findings`, each with ID, originating probe ID, severity, summary, and optional reproduction reference;
- elapsed `duration`.

Required/optional status and weights come from the trusted profile, not from a candidate-controlled report field. A consumer must compare the observed probe IDs and versions against its independently trusted profile. Missing, duplicate, unknown, or mismatched probe results must not be treated as complete.

The current report model does not yet carry every explanatory field described in earlier design drafts (for example, a structured expected-versus-observed payload or replay identity). Do not assume those fields exist in the v1 model.

## Score and history

For a complete campaign, the evaluator computes a weighted assertion score from the trusted profile and observed results. The score is null when required evidence is incomplete. A score of 100 does not override a blocking finding or a failed required invariant.

Comparable averages and deltas require the same profile identity/version and scoring policy. Keep attempts distinct and retain every report; a later pass must not overwrite a prior failed attempt.

## Current report-digest algorithm and interoperability boundary

`RunReportIntegrity` currently:

1. serializes the report using `System.Text.Json` with camel-case property naming, null/default fields retained, and compact output;
2. sorts each probe's findings by ordinal finding ID, then by serialized finding content as a deterministic tie-breaker;
3. sorts probe results by ordinal probe ID, then by serialized probe-result content as a deterministic tie-breaker;
4. sets `reportDigest` to null for the digest input;
5. computes SHA-256 over the resulting UTF-8 JSON bytes and formats the digest as lowercase `sha256:` hexadecimal.

This is the current implementation's deterministic digest algorithm. It is **not RFC 8785 JSON Canonicalization Scheme (JCS)**, and it is not a digital signature or proof of provider authenticity. The host-receipt ES256 signature path has a separate JCS/domain-separator contract; do not reuse that receipt canonicalization path as though it were the run-report digest algorithm.

Because the report's external JSON schema and cross-runtime serialization rules are not yet frozen, independent consumers must not assume that reserializing arbitrary JSON with a different runtime will reproduce the digest. Before production provider integration, publish a strict version-1 wire schema, pin all serialization details needed for independent recomputation (or define a versioned interoperable canonicalization contract), and add shared positive/negative fixtures tested by both Gauntlet and CiAi. Do not silently change the v1 digest algorithm; any incompatible contract change requires an explicit versioned decision.

## Gate evaluation

A consumer evaluates, independently of the report's own claims:

1. exact repository and candidate commit match;
2. exact artifact and optional manifest digest match;
3. report schema and digest validity under the agreed wire contract;
4. provider identity/trust and profile/version trust;
5. required probe inventory completeness against the trusted profile;
6. required probe outcomes and assertion consistency;
7. blocking finding severity policy;
8. freshness, run identity, and attempt ordering.

Any unknown or missing required predicate is non-passing. **CiAi owns provider trust, exact CI-run correlation, and the final evidence/gate decision.** A Gauntlet evaluator result is evidence input, not an authorization.

## Badge projection

A status projection should identify candidate SHA, run ID/attempt, profile version, verdict, score (when valid), comparable average/delta, and history counters, with a link to the underlying report.

- Yellow: verified never-tested state for this exact candidate.
- Red: valid completed failing run for this exact candidate.
- Green: valid completed passing run for this exact candidate.
- Neutral: stale, ambiguous, incomplete, invalid, or untrusted state.

A status endpoint must never serve a prior candidate's green result as the current candidate's result. The badge is presentation, not evidence or gate authority.
