# Disaster Recovery

[Previous lesson](12-fault-tolerance.md) · [Module index](README.md) · [Next lesson](14-rpo-and-rto.md)

## What it means

**Disaster recovery (DR)** restores service and trustworthy data after a major disruption, such as regional loss, destructive changes or corruption. It includes procedures, people, authority and evidence, not only a standby site.

## Why it matters

A disaster can disable dependencies, credentials or the management plane you normally use to fix incidents. Recovery must be planned and practiced before those tools are unavailable.

## Everyday analogy

A theater has an evacuation plan, offsite records and an alternative venue. Owning a spare building is not enough if nobody knows how to staff it or honor existing tickets.

## Follow a booking request

1. Decide which booking features must return first and their recovery targets.
2. Keep backups and independently accessible recovery credentials. Prepare critical network, identity, routing and data dependencies.
3. In a drill, restore or promote the data authority, prevent stale writers and verify real booking operations while reconciling payments.
4. Recover nonessential features later and verify controlled failback when appropriate.

## Worked example

A regional standby can open in two minutes, but receipt object keys and payment credentials require 45 minutes to restore. If those dependencies are essential to checkout, the real RTO is not two minutes. A prioritized limited system may restore browsing earlier under a different objective.

## Design tradeoffs and production signals

Choose recovery posture by measured targets, failure risks and cost. Test restoring backups separately from failing over replicas. Maintain runbooks and contacts independently. Monitor restore test success, data-loss gaps, missing dependencies and time to safe customer service.

## Practice

Can a replica alone handle a logical deletion that was instantly replicated?

<details>
<summary>Worked answer</summary>

Not necessarily. You may need an older backup and recovery logs, plus reconciliation of later valid operations. Test that exact scenario rather than only region failover.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/disaster-recovery)
