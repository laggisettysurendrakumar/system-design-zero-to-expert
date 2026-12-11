# Active-Active Architecture

[Previous lesson](12-multi-region-architecture.md) · [Module index](README.md) · [Next lesson](14-active-passive-architecture.md)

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

## Design tradeoffs and production signals

Use when simultaneous service justifies complexity, often when latency or uptime goals require it. Prove data and control-plane behavior during partitions. Monitor per-region capacity, write-owner conflicts, replication, and actual traffic distribution. Do not equate active-active traffic with unrestricted multi-writer semantics.

## Practice

A system serves reads in both regions but writes each event in only its owner region. Can its application tier still be active-active?

<details>
<summary>Worked answer</summary>

Yes. Both regions serve live application traffic. Describe write ownership separately to avoid promising independent concurrent writes on the same event.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/reference-architecture-traffic-manager-application-gateway)
