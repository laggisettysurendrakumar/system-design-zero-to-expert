# Eventual Consistency

[Previous lesson](02-strong-consistency.md) · [Module index](README.md) · [Next lesson](04-causal-consistency.md)

**Before you start.** Know that replicas can apply updates at different times.

**Learning objective.** Explain what convergence promises and build a repair plan for missed updates.

## What it means

**Eventual consistency** means different copies can temporarily disagree and are expected to converge if updates stop and the needed changes are delivered and processed. By itself it does not promise convergence within a given number of seconds, or guarantee that successive reads never go backward.

## Why it matters

Some experiences can keep working from a nearby copy during delay or disruption. A public catalog can tolerate a short delay, while charging money or selling shared inventory needs a stronger authority.

## Everyday analogy

Shop noticeboards receive updated schedules at different times. They should eventually display the same version if all updates arrive. If a branch never gets the update, calling it “eventually consistent” doesn't repair the noticeboard.

## Follow a booking request

1. The authoritative catalog changes a show's description and emits a versioned update.
2. Regional projections apply it asynchronously. A reader sent to another region may briefly see the old version.
3. Use a defined version or merge rule to handle duplicate and reordered changes; confirm how deletions propagate.
4. Compare regional versions and repair copies that did not catch up. Verify bookings at the authoritative seat service.

## Worked example

Region A gets version 9 at 10:00:01 and B gets it at 10:00:08. From one client hopping between them, seeing 9 and then 8 can be consistent with an eventual model. If that user experience is bad, add intentionally monotonic session routing or require a minimum version.

## Decision walkthrough — Compare catalog versions

The cinema publishes schedule version 9. A gets it at second 1 and B at second 8. A viewer routed to A at second 2 and B at second 5 sees 9 followed by 8. Both copies agree after the update arrives. Seven seconds of observed divergence does not establish a maximum. Track a visibility target separately and measure how often replicas exceed it. If delivery stops, compare versions with the source and repair missing state.

```mermaid
flowchart TD
  A["Compare catalog versions"] --> B{"Replicas agree with source?"}
  B -->|Yes| C["Record convergence"]
  B -->|No| D["Replay missing update"]
  D --> E{"Versions now agree?"}
  E -->|Yes| C
  E -->|No| F["Rebuild stale projection"]
```

**A second domain.** A podcast directory can show yesterday’s description briefly. A producer deleting a mistaken episode needs faster confirmation. Check the authoritative record for removal and track which directories still advertise the episode.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for t in [0,1,5,8]:
    a = 8 + int(t>=1)
    b = 8 + int(t>=8)
    print((a,b),end=" ")
```

Expected output

```text
(8, 8) (9, 8) (9, 8) (9, 9)
```

At second zero both copies agree with each other but could already lag the writer. Lab 10 demonstrates eventual replay after interruption. Remove B’s delivery in this model and agreement never returns without repair.

## Design tradeoffs and production signals

Use it for data that may lag and define an operational freshness target separately. Monitor oldest pending update, replica divergence and time to recover after a disruption. Define explicit conflict and deletion handling; stopping new writes does not guarantee convergence in a broken pipeline.

## Practice

All replicas eventually agree on a description, but users saw the old copy for 45 seconds. Did the system necessarily violate eventual consistency?

<details>
<summary>Worked answer</summary>

No. It may still violate your product's freshness target. Eventual convergence and a 10-second freshness promise are different requirements and need separate tests.

</details>

## Interview scenario

What conditions do you need to promise eventual agreement?

<details>
<summary>Worked answer</summary>

Assume updates eventually stop for the item, communication and repair resume and conflicting versions resolve consistently. A permanent missing update or incompatible merge policies can prevent convergence.

</details>

## What to remember

Separate the promise of eventual agreement from a measured freshness deadline and from a user’s session guarantees.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
