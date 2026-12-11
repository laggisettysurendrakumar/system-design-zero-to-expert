# Rollbacks

[Previous lesson](18-canary-deployments.md) · [Module index](README.md) · [Next lesson](20-feature-flags.md)

## What it means

A **rollback** restores an earlier working release or configuration. A **roll-forward** applies a corrective change while keeping the newer data or software state. Neither is guaranteed to reverse real-world actions that already happened.

## Why it matters

When a release fails, the fastest way to stop harm may be to undo a route or flag. If the release changed stored data incompatibly, restoring old code can make the problem worse.

## Everyday analogy

Reopening yesterday's box office works when yesterday's staff can read today's ledger. Removing a sign does not cancel payments or undo tickets already given to customers.

## Follow a booking request

1. Detect an objective release regression and halt further rollout.
2. Identify what changed: code, configuration, schema, data, or external effects.
3. Disable the narrow feature or revert an artifact only when authoritative state is compatible. Otherwise use an approved roll-forward or data recovery path.
4. Verify booking correctness and latency after mitigation; reconcile customer outcomes that occurred during the incident.

## Worked example

A deployment drops an old price column after a migration. Reverting only the API makes it crash when looking for that column. Delay destructive schema steps until old readers are gone, and keep compatibility until the rollback window ends.

## Design tradeoffs and production signals

Build reversibility into releases through immutable artifacts and staged compatible migrations. Record who can trigger recovery, how to verify health, and which effects need reconciliation. Measure rollback success and duration in drills. Avoid blanket “rollback always works” policies.

## Practice

The deployment dashboard says rollback succeeded, but customers cannot read their purchases. Is recovery complete?

<details>
<summary>Worked answer</summary>

No. The artifact switch completed, not the customer workflow. Investigate compatibility and verify real booking reads and write correctness before closing the incident.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/operational-excellence/safe-deployments)
