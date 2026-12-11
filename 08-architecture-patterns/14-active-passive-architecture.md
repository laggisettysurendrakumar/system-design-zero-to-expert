# Active-Passive Architecture

[Previous lesson](13-active-active-architecture.md) · [Module index](README.md) · [Next lesson](15-clean-architecture.md)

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

## Design tradeoffs and production signals

Use when reduced complexity matters and the downtime and data loss during promotion fit the product. Monitor standby drift, promotion time, replication gaps, capacity and access. Keep restore drills current and check dependencies a passive region rarely uses.

## Practice

The standby database is three minutes behind and the target loss window is one minute. Should an instant promotion be called a successful recovery?

<details>
<summary>Worked answer</summary>

Not under that data-loss target unless another verified recovery source closes the gap. Report the shortfall and choose between waiting, safe degraded behavior or a specifically authorized recovery policy.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/reference-architecture-traffic-manager-application-gateway)
