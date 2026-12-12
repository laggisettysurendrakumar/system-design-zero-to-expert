# Active-Active Architecture

[Previous lesson](12-multi-region-architecture.md) · [Module index](README.md) · [Next lesson](14-active-passive-architecture.md)

**Before you start.** Recognize independent readers and exclusive writers.

**Learning objective.** Decide which operations can run in both active regions.

## What it means

**Active-active** means multiple deployments serve live traffic at the same time. This can apply to reads, application traffic or writes; the label alone does not say whether several regions can write the same record.

## Why it matters

Both regions can contribute capacity and provide nearby responses. They also need safe rules for concurrent updates, plus enough spare capacity if one stops serving.

## Everyday analogy

Two box offices open every day. Both can answer questions. They might each sell only their own assigned blocks of seats, or coordinate every shared-seat sale. Opening both doesn't mean they can independently sell the same place.

## Follow a booking request

1. Send users to suitable healthy regions for public queries and account operations.
2. For a given show, route authoritative writes to its designated owner or verified globally coordinated datastore.
3. Define when other regions may accept writes, how ownership changes, and what happens when regions cannot communicate.
4. Test shifting live traffic without overloading survivors or producing stale ownership.

## Worked example

Two regions each serve 60% of their safe capacity. If one disappears and both carry equal load, the survivor faces 120% without scaling or shedding. Active-active has no magical spare capacity; either design for the full emergency load or plan a deliberate degraded mode.

## Decision walkthrough — Submit reservation

Both cinema regions serve schedules. A owns shows 1 through 60 and B owns shows 61 through 100. A buyer in B requesting show 12 must reach A’s authority. If the connection fails, keep browsing available and decline to confirm that seat independently. At 1,000 requests per second with 15% crossing the ownership boundary, 150 depend on the interregional link. Test this group separately from locally served requests.

```mermaid
flowchart TD
  A["Submit reservation"] --> B{"Region owns show?"}
  B -->|Yes| C["Run conditional claim"]
  B -->|No| D["Forward to owner"]
  D --> E{"Owner accepts responsibility?"}
  E -->|Yes| C
  E -->|No| F["Defer confirmation"]
```

**A second domain.** Two campuses accept local room reservations. Assign each room to one campus. Moving a room to another owner requires a verified handoff, even if both campuses remain online for their own rooms.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
requests = [("A",12),("B",12),("B",80),("A",90)]
for region,show in requests:
    owner = "A" if show<=60 else "B"
    print("local" if region==owner else "forward",end=" ")
```

Expected output

```text
local forward local forward
```

Both regions handle traffic. Each show still has one write authority. Lab 17 separates the decision from the display model. Decide which side can tolerate a delayed update across regions.

## Design tradeoffs and production signals

Use when simultaneous service justifies complexity, often when latency or uptime goals require it. Prove data and control-plane behavior during partitions. Monitor per-region capacity, write-owner conflicts, replication, and actual traffic distribution. Do not equate active-active traffic with unrestricted multi-writer semantics.

## Practice

A system serves reads in both regions but writes each event in only its owner region. Can its application tier still be active-active?

<details>
<summary>Worked answer</summary>

Yes. Both regions serve live application traffic. Describe write ownership separately to avoid promising independent concurrent writes on the same event.

</details>

## Interview scenario

Why not resolve conflicting paid seats by selecting the latest timestamp?

<details>
<summary>Worked answer</summary>

Selecting a row cannot undo two promises. Coordinate the claim before confirming, partition exclusive inventory or stop the affected operation during disconnection.

</details>

## What to remember

Active traffic in several regions does not require every region to decide every write.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/reference-architecture-traffic-manager-application-gateway)
