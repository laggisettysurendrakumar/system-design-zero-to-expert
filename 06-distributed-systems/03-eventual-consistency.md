# Eventual Consistency

[Previous lesson](02-strong-consistency.md) · [Module index](README.md) · [Next lesson](04-causal-consistency.md)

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

## Design tradeoffs and production signals

Use it for data that may lag and define an operational freshness target separately. Monitor oldest pending update, replica divergence and time to recover after a disruption. Define explicit conflict and deletion handling; stopping new writes does not guarantee convergence in a broken pipeline.

## Practice

All replicas eventually agree on a description, but users saw the old copy for 45 seconds. Did the system necessarily violate eventual consistency?

<details>
<summary>Worked answer</summary>

No. It may still violate your product's freshness target. Eventual convergence and a 10-second freshness promise are different requirements and need separate tests.

</details>

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
