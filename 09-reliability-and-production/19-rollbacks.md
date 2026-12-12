# Rollbacks

[Previous lesson](18-canary-deployments.md) · [Module index](README.md) · [Next lesson](20-feature-flags.md)

**Before you start.** Understand how application code and database schemas evolve together.

**Learning objective.** Choose between rollback, feature disablement and a forward repair.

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

## Decision walkthrough — Detect release regression

The cinema’s old API expects a price column that a migration removed. Restoring the binary will fail immediately. Stop further rollout, identify the last compatible release and determine whether a tested feature switch can bypass the failing path. If needed, restore a compatible field from verified current data and deploy a forward repair. Preserve valid new bookings. Never restore the entire database to yesterday merely to recover a column. Compare booking totals and sample receipts afterward.

```mermaid
flowchart TD
  A["Detect release regression"] --> B{"Previous release compatible?"}
  B -->|Yes| C["Restore verified version"]
  B -->|No| D["Repair compatibility first"]
  D --> E{"Rollback checks now pass?"}
  E -->|Yes| C
  E -->|No| F["Use safe forward repair"]
```

**A second domain.** A shop changes tax rounding for 2,000 orders. Reverting code prevents additional mistakes but leaves existing incorrect invoices. Build a separate reviewed correction process keyed by invoice ID so repeated reconciliation cannot credit an order twice.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
versions = {"old":{"price"},"current":{"amount"}}
schema = {"amount"}
print(sorted(k for k,v in versions.items() if v<=schema),end=" ")
schema.add("price")
print(sorted(k for k,v in versions.items() if v<=schema))
```

Expected output

```text
['current'] ['current', 'old']
```

The second schema permits both readers structurally. It does not populate correct values. Lab 22 provides a feature switch. Identify which stored effects survive a flag change.

## Design tradeoffs and production signals

Build reversibility into releases through immutable artifacts and staged compatible migrations. Record who can trigger recovery, how to verify health, and which effects need reconciliation. Measure rollback success and duration in drills. Avoid blanket “rollback always works” policies.

## Practice

The deployment dashboard says rollback succeeded, but customers cannot read their purchases. Is recovery complete?

<details>
<summary>Worked answer</summary>

No. The artifact switch completed, not the customer workflow. Investigate compatibility and verify real booking reads and write correctness before closing the incident.

</details>

## Interview scenario

At 20 incorrect receipts per minute, how many need review after a seven-minute rollback?

<details>
<summary>Worked answer</summary>

About 140 if the rate is constant. Use actual operation IDs and the impact window to find the affected set, verify corrections and track failures separately.

</details>

## What to remember

Stop new damage first. Recover compatible execution and repair previously committed effects as separate tasks.

## Further reading and practice

[C# lab — feature flags](../hands-on-labs/csharp/22-feature-flags/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/operational-excellence/safe-deployments)
