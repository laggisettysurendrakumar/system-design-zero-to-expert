# Disaster Recovery

[Previous lesson](12-fault-tolerance.md) · [Module index](README.md) · [Next lesson](14-rpo-and-rto.md)

**Before you start.** Understand a standby and an independent backup.

**Learning objective.** Build a recovery sequence around the user journey and its slowest prerequisite.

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

## Decision walkthrough — Recover region

The cinema standby starts in two minutes. Payment access and receipt references need 45 minutes. If recovery work runs in parallel, complete checkout still waits at least 45 minutes. Add five minutes for verified synthetic bookings and the earliest safe opening is minute 50. Restore browsing earlier only if customers can see that payment remains unavailable. Fence the old writer, compare confirmed IDs with payment records and test retrieval of a receipt before reopening the entire path.

```mermaid
flowchart TD
  A["Recover region"] --> B{"Critical dependencies ready?"}
  B -->|Yes| C["Run end-to-end validation"]
  B -->|No| D["Restore missing configuration and data"]
  D --> E{"Dependencies recovered?"}
  E -->|Yes| C
  E -->|No| F["Keep affected operation unavailable"]
```

**A second domain.** A university restores the student database but cannot issue certificates because document templates are missing. Keep versioned templates and verify a sample document as part of each restore drill.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
tasks = [2,45,12]
verify = 5
print(max(tasks)+verify,sum(tasks)+verify)
```

Expected output

```text
50 64
```

The first result assumes independent work. The second runs every task sequentially. Lab 10 covers standby replay. Add the missing business and operational checks when drafting a regional drill.

## Design tradeoffs and production signals

Choose recovery posture by measured targets, failure risks and cost. Test restoring backups separately from failing over replicas. Maintain runbooks and contacts independently. Monitor restore test success, data-loss gaps, missing dependencies and time to safe customer service.

## Practice

Can a replica alone handle a logical deletion that was instantly replicated?

<details>
<summary>Worked answer</summary>

Not necessarily. You may need an older backup and recovery logs, plus reconciliation of later valid operations. Test that exact scenario rather than only region failover.

</details>

## Interview scenario

What if the incident was accidental deletion replicated to the standby?

<details>
<summary>Worked answer</summary>

Stop further destructive processing and preserve evidence. Restore a separate copy to a verified earlier point, reconcile later valid changes and test it before redirecting users.

</details>

## What to remember

Plan recovery around a usable customer outcome. Test dependencies and restoration independently of routine replication.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/disaster-recovery)
