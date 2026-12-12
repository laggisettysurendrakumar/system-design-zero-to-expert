# Write-Back

[Previous lesson](09-write-around.md) · [Module index](README.md) · [Next lesson](11-cache-eviction.md)

**Before you start.** Know when a caller receives an acknowledgment.

**Learning objective.** Compute the amount of acknowledged work exposed before a deferred flush.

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

## Decision walkthrough — Receive counter batch

Cinema page counters accept 200 increments per second and flush every five seconds. A failure just before a flush can expose nearly 1,000 increments if they exist only in memory. Coalescing increments saves writes but changes what success means. For paid tickets, require a durable record before acknowledgment. For approximate views, publish the loss budget and monitor the oldest pending batch.

```mermaid
flowchart TD
  A["Receive counter batch"] --> B{"Already persisted?"}
  B -->|Yes| C["Confirm durable batch"]
  B -->|No| D["Flush with stable ID"]
  D --> E{"Commit confirmed?"}
  E -->|Yes| C
  E -->|No| F["Retain for retry"]
```

**A second domain.** A drawing editor groups brush strokes before uploading. A durable local journal can replay unsent changes after restart. Give each batch an ID so an uncertain response does not apply the strokes twice.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
seen = set()
total = 0
for batch,delta in [(1,40),(1,40),(2,15)]:
    if batch not in seen:
        total += delta
        seen.add(batch)
print(total, len(seen))
```

Expected output

```text
55 2
```

Without deduplication the total would be 95. Persist the applied ID and total atomically. The outbox lab illustrates durable intent. A volatile buffer alone cannot recover an unflushed batch.

## Design tradeoffs and production signals

Use when durability and delay tradeoffs are explicit, traffic benefits from batching, and recovery has been tested. Avoid acknowledging confirmed bookings from volatile write-back state. Measure oldest unflushed update, backlog, recovery time, dropped writes, and duplicate effects. A durable intermediate log shifts the guarantee boundary rather than making two stores atomic.

## Practice

A metric flush retries after the store committed, but before it acknowledged. Can you safely apply the same additive update again?

<details>
<summary>Worked answer</summary>

Not by default. It can count the batch twice. Persist a batch ID with the effects or use another deduplication technique that matches the target's consistency and recovery guarantees.

</details>

## Interview scenario

What happens if incoming work exceeds flush capacity by 30 events per second for ten minutes?

<details>
<summary>Worked answer</summary>

The queue grows by 18,000 events. Bound memory, apply backpressure and restore flush capacity before promising further durable acceptance.

</details>

## What to remember

Account for unflushed work, replay identity and queue growth before promising success.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
