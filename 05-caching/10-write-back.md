# Write-Back

[Previous lesson](09-write-around.md) · [Module index](README.md) · [Next lesson](11-cache-eviction.md)

## What it means

**Write-back**, also called write-behind, accepts an update in an intermediate layer and persists it to the final store later. The intermediate state is **dirty** until the target has recorded the change. This is a design pattern, not a guarantee that an ordinary memory cache is safe to acknowledge from.

## Why it matters

Deferring writes can smooth bursts or combine frequent updates. It changes what “success” means: an acknowledged update can be lost if the intermediate state is not durable, and the source may show an older value until flushing finishes.

## Everyday analogy

A team collects survey cards at the counter and delivers them to the office in batches. Batch delivery is efficient, but a fire before delivery could destroy cards. A durable, replicated outbox is more like recording each receipt locally before promising it is accepted.

## Follow a booking request

1. For a tolerable metric such as event-page view counts, accept increments under a clearly specified loss policy.
2. If acknowledged loss is not acceptable, record each update in a durable recoverable log before success rather than relying on volatile cache memory.
3. Flush grouped updates to storage with sequence numbers or stable identifiers; handle duplicates and out-of-order delivery.
4. Surface pending age and backpressure when the flush path cannot keep up. Never silently evict unflushed authoritative state.

## Worked example

The app receives 1,000 increments/s, batches them every five seconds, and crashes just before flushing. Up to roughly 5,000 increments could be missing if only volatile memory held them. Whether that is acceptable differs for approximate popularity metrics and purchase receipts.

## Design tradeoffs and production signals

Use when durability and delay tradeoffs are explicit, traffic benefits from batching, and recovery has been tested. Avoid acknowledging confirmed bookings from volatile write-back state. Measure oldest unflushed update, backlog, recovery time, dropped writes, and duplicate effects. A durable intermediate log shifts the guarantee boundary rather than making two stores atomic.

## Practice

A metric flush retries after the store committed, but before it acknowledged. Can you safely apply the same additive update again?

<details>
<summary>Worked answer</summary>

Not by default. It can count the batch twice. Persist a batch ID with the effects or use another deduplication technique that matches the target's consistency and recovery guarantees.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
