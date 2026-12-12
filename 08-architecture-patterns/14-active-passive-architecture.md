# Active-Passive Architecture

[Previous lesson](13-active-active-architecture.md) · [Module index](README.md) · [Next lesson](15-clean-architecture.md)

**Before you start.** Know what a standby replica contains.

**Learning objective.** Estimate takeover time and prevent an unsafe return to the original region.

## What it means

**Active-passive** means one deployment normally serves the workload and another is held ready to take over. A standby can be **hot** (near ready), **warm** (partly scaled or initialized), or **cold** (built or restored on demand). The terms are meaningful only with measured recovery time.

## Why it matters

Keeping one active authority often simplifies write correctness. A standby can reduce downtime, but can lag, have different configuration, or fail to meet capacity unless it is regularly tested.

## Everyday analogy

A theater keeps a backup ticket desk closed. A trained operator with a current ledger can open quickly. An empty desk that needs power, stock, and cash handling takes longer, even if everyone calls it the backup.

## Follow a booking request

1. Send normal booking writes to the active region. Replicate durable data and prepare the standby's settings and dependencies.
2. On failure, verify the old writer is fenced before promoting the standby.
3. Bring the replacement to required capacity and verify data position and payment integrations. Shift routing in a controlled way.
4. Reconcile writes with unknown outcomes. Plan failback as another migration rather than a reverse DNS change.

## Worked example

Customer traffic shifts in 30 seconds, but reconstructing the inventory writer takes 12 minutes. The measured booking recovery is at least 12 minutes, not under a minute. Separate routing recovery from actual user success.

## Decision walkthrough — Evaluate standby

The cinema standby needs 20 seconds to detect failure, 15 to block the old writer, 35 to replay logs and 20 to pass checks and change routing. If sequential, this is 90 seconds. A one-minute recovery goal is missed even if both machines have ample capacity. Keep the standby warm, rehearse promotion and validate the original operation history before accepting new holds. During failback, rebuild the old region as a follower and verify it has caught up before transferring ownership again.

```mermaid
flowchart TD
  A["Evaluate standby"] --> B{"Old writer fenced and history ready?"}
  B -->|Yes| C["Promote and verify"]
  B -->|No| D["Recover missing prerequisites"]
  D --> E{"All promotion checks pass?"}
  E -->|Yes| C
  E -->|No| F["Remain unavailable for writes"]
```

**A second domain.** A payroll team maintains a standby office. Copies of employee records alone are insufficient if payroll approvals or payment connections are unavailable there. Rehearse the complete pay run with synthetic records.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
steps = {"detect":20,"fence":15,"replay":35,"route":20}
print(sum(steps.values()),sum(steps.values())-60)
```

Expected output

```text
90 30
```

The second value is the missed target in seconds. Lab 10 measures a portion of replay behavior. Do not treat standby catch-up time as the full recovery time.

## Design tradeoffs and production signals

Use when reduced complexity matters and the downtime and data loss during promotion fit the product. Monitor standby drift, promotion time, replication gaps, capacity and access. Keep restore drills current and check dependencies a passive region rarely uses.

## Practice

The standby database is three minutes behind and the target loss window is one minute. Should an instant promotion be called a successful recovery?

<details>
<summary>Worked answer</summary>

Not under that data-loss target unless another verified recovery source closes the gap. Report the shortfall and choose between waiting, safe degraded behavior or a specifically authorized recovery policy.

</details>

## Interview scenario

Is a standby five seconds behind certain to lose five seconds of purchases?

<details>
<summary>Worked answer</summary>

Inspect what data was durably received versus applied. Recoverable logs might still contain those purchases. Verify the acknowledgment policy and reconcile uncertain IDs before declaring loss.

</details>

## What to remember

Measure the full takeover and return path. A standby needs both data and operational readiness.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/reference-architecture-traffic-manager-application-gateway)
