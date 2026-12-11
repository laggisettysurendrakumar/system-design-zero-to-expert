# BASE Properties

[Previous lesson](16-acid-properties.md) · [Module index](README.md) · [Next lesson](18-transaction-isolation-levels.md)

## What it means

**BASE** is shorthand for **Basically Available, Soft state, Eventually consistent**. It describes a design tendency, not a formal checklist every database implements. **Eventual consistency** means replicas or views can differ for a while and are expected to converge if writes stop and the required updates are delivered and processed.

## Why it matters

Some experiences can stay useful with slightly old data. A catalog can keep showing events while a derived availability count catches up. Other actions, like guaranteeing a seat, cannot treat a stale view as the authority.

## Everyday analogy

Local noticeboards may show yesterday's cinema poster until each one gets the new poster. Eventually they should match. The board can help you decide what to browse, but it can't promise that a seat is yours.

## Follow a booking request

1. Record a hold in the authoritative booking system.
2. Publish a change with a stable identifier and version so a display view can apply it safely even when messages repeat or arrive late.
3. Show the derived seat count as approximate where appropriate. Verify using the authoritative write path on checkout.
4. Measure how long the view takes to catch up, and repair missing or stuck updates instead of assuming “eventually” guarantees success without operations.

## Worked example

A display shows ten seats free because its latest processed update is 15 seconds old. The booking service now has only two. Keeping browsing available with an approximate count can be acceptable; guaranteeing ten seats from that count is wrong. A product freshness target such as 99% of updates visible within five seconds helps operators tell normal short lag from an incident.

## Design tradeoffs and production signals

Use asynchronous projections for work that tolerates stale views, then define an explicit lag objective, conflict rules, and recovery path. BASE and ACID are not mutually exclusive choices for a whole system: the seat writer can use ACID transactions while its search index updates asynchronously. Monitor oldest pending update, end-to-end freshness, and mismatches that persist beyond expected lag.

## Practice

The queue is empty, but a seat count has stayed wrong all day. Does eventual consistency mean the team should just wait?

<details>
<summary>Worked answer</summary>

No. Convergence requires delivery and correct processing. Check failed messages, versions and the projection, compare with the authoritative data, and replay or repair under a documented procedure.

</details>

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
