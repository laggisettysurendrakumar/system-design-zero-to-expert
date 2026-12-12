# BASE Properties

[Previous lesson](16-acid-properties.md) · [Module index](README.md) · [Next lesson](18-transaction-isolation-levels.md)

**Before you start.** Understand that a display can be a copy of stored data.

**Learning objective.** Decide which screens may show old information and prevent delayed messages from reversing newer updates.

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

## When should the cinema hide the count?

At noon the cinema publishes version 40 with ten free seats. Version 41 reports six and version 42 reports two. If the network delivers 42 first and then 41, blindly replacing the display changes two back to six. Store the version alongside the value and replace both together only when the incoming version is newer. Use a version sequence scoped to this show.

This works because the message contains the whole current count. If each message instead says subtract four, skipping an earlier message loses a change. Detect gaps, fetch a fresh snapshot and resume from its version. While recovering, replace an unreliable exact count with a prompt to check availability. The final reservation must still consult live inventory.

Suppose 9,875 of 10,000 published changes become visible within five seconds. That is 98.75%. A 99% target allows 100 late changes. There were 125, so the team missed the target by 25. Include outstanding changes whose deadline passed, or an entirely stopped consumer could appear healthy.

**Parcel tracking.** A tracking page can show the last known depot with an update time. A delayed scan must not move a delivered parcel back to in transit. Keep historical scans for investigation while deriving the current status from the authoritative sequence.

```mermaid
flowchart TD
A[Receive update] --> B{Newer version?}
B -->|No| C[Ignore duplicate or stale update]
B -->|Yes| D{Complete snapshot?}
D -->|Yes| E[Replace count and version together]
D -->|No| F{Next expected change?}
F -->|Yes| G[Apply change once]
F -->|No| H[Fetch authoritative snapshot]
H --> B
```

## Experiment — Deliver snapshots out of order

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
version, free = 40, 10
for incoming, count in [(42, 2), (41, 6), (42, 2), (43, 3)]:
    if incoming > version:
        version, free = incoming, count
    print(incoming, version, free)
```

Expected output

```text
42 42 2
41 42 2
42 42 2
43 43 3
```

Version 43 represents a cancellation. A rule that always takes the lowest count would incorrectly hide the newly available seat. The loop runs sequentially. Multiple consumers need a conditional update that checks and writes the version atomically.

**[C# lab](../hands-on-labs/csharp/10-postgres-replication/README.md)** — Observe how long a marker takes to appear on the standby. Compare database replay with an application building a display from messages. Which one needs the application’s own version check?

## Design tradeoffs and production signals

Use asynchronous projections for work that tolerates stale views, then define an explicit lag objective, conflict rules, and recovery path. BASE and ACID are not mutually exclusive choices for a whole system: the seat writer can use ACID transactions while its search index updates asynchronously. Monitor oldest pending update, end-to-end freshness, and mismatches that persist beyond expected lag.

## Practice

The queue is empty, but a seat count has stayed wrong all day. Does eventual consistency mean the team should just wait?

<details>
<summary>Worked answer</summary>

No. Convergence requires delivery and correct processing. Check failed messages, versions and the projection, compare with the authoritative data, and replay or repair under a documented procedure.

</details>

## Interview scenarios

1. A display has received no messages for an hour. Is it stale?
2. Can a team promise convergence after losing the final update?

<details>
<summary>Worked answers</summary>

1. A quiet show might have no new bookings. Compare the display version with the source and monitor a periodic progress signal to distinguish inactivity from a stalled consumer.
2. Only with some repair mechanism. Replay retained events or compare the projection with a fresh snapshot and repair differences. Waiting alone cannot reconstruct a lost message.

</details>

## Key takeaways

Define a freshness target, detect missing progress and decide how users can continue safely while the copy catches up.

## References

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
