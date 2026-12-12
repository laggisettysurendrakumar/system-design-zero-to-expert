# Key-Value Databases

[Previous lesson](03-document-databases.md) · [Module index](README.md) · [Next lesson](05-graph-databases.md)

**Before you start.** Know how a dictionary retrieves a value by name.

**Learning objective.** Choose a key for retries and explain what must survive expiry.

## What it means

A **key-value database** stores a value under a unique lookup key. Give it the key and it can return, replace, or delete the value. A value might be a string, a structured item, or a blob of bytes, depending on the engine.

## Why it matters

Direct lookup is useful when the application already knows the identifier. It can retrieve a hold by its ID without scanning every hold. If users instead need “all holds expiring in the next minute,” an exact-key lookup alone doesn't answer that question.

## Everyday analogy

A coat-check ticket points to one coat. You can retrieve the right coat quickly if you have the number; you cannot find all blue coats just by handing over a number. Some databases add indexes or range queries, which are extra capabilities, not properties of the basic model.

## Follow a booking request

1. Form a key such as `hold:tenant-42:abc123`, keeping the tenant boundary explicit. Check caller authorization independently of the key.
2. Store the seat ID, expiry, and outcome under that key. For a new idempotent attempt, atomically create it only if it doesn't exist. In a race, the losing request reads the existing state rather than creating another attempt.
3. Enforce the expiry timestamp in application logic when deciding whether the hold is live. A background deletion feature might clean up later rather than exactly at that time.
4. Keep the seat ownership rule in the authoritative write path. Uniqueness of the hold key does not prevent two different holds for one seat.

## Worked example

A client retries purchase attempt X three times. All three use the same key and one stored outcome. A client with a new attempt Y gets a different key, so a separate seat rule must decide whether Y can reserve the same seat. If the app compares request parameters for the same key, it can reject reuse of X for a different seat.

## When the buyer loses the confirmation

The cinema receives attempt X for A12. Before doing work, it conditionally creates a pending record scoped to the customer and operation. Only the creator starts the purchase. A duplicate finds pending and gets a status response. Once the booking commits, the record points to the confirmed booking ID. A retry for A13 using X is a conflict because the stored request details differ.

Imagine the worker stops after committing but before updating the pending record. An expiry timer cannot tell whether the purchase succeeded. Store the attempt ID alongside the durable booking under a uniqueness rule. A recovery worker can then find the booking and repair the pending entry. If the outcome remains uncertain, keep it pending while you reconcile.

At 50 fresh attempts per second for 24 hours, 4,320,000 records accumulate. At 300 bytes each that is about 1.30 GB before overhead. Shorter retention saves space but may leave returning clients outside the retry window.

**Parcel lockers.** A collection code can point directly to a locker number. Finding every occupied locker in a building is a different query. Maintain a building directory if that query is frequent and plan how to repair it after a missed update.

```mermaid
flowchart TD
A[Attempt arrives] --> B{Create pending entry?}
B -->|Yes| C[Commit booking with attempt ID]
C --> D[Save result]
B -->|Already exists| E{Same seat?}
E -->|No| F[Reject changed request]
E -->|Yes| G{Result available?}
G -->|Yes| H[Return saved result]
G -->|No| I[Check durable booking]
```

## Experiment — Replay a purchase

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
saved = {}
for attempt, seat in [("X","A12"), ("X","A12"), ("X","A13"), ("Y","A12")]:
    key = ("tenant-42", "buyer7", attempt)
    if key not in saved:
        saved[key] = seat
        print("check inventory")
    elif saved[key] == seat:
        print("replay")
    else:
        print("conflict")
```

Expected output

```text
check inventory
replay
conflict
check inventory
```

Y still needs an inventory check. The dictionary demonstrates matching only and assumes sequential processing. A production implementation needs atomic creation and a durable outcome before replaying success.

**[C# lab](../hands-on-labs/csharp/06-redis-caching/README.md)** — Follow a cache miss. Identify why rebuilding a catalog value is safe while repeating a purchase after a missing key could create a second charge.

## Design tradeoffs and production signals

Choose key-value storage when direct lookups dominate. Read an engine's consistency, conditional-write, retention, and recovery guarantees before using it as authoritative storage. Beware of hot keys and unbounded key growth. Observe request latency, per-key or per-partition skew, expired-record handling, and backend saturation.

## Practice

The app can find each hold by ID. What must change to list holds by expiry without scanning the whole key space?

<details>
<summary>Worked answer</summary>

Add an access path keyed or indexed by expiry, such as a bounded time bucket with an order within that bucket. Maintain its consistency with the authoritative hold state and handle duplicate or late index entries.

</details>

## Interview scenarios

1. How much raw storage would six hours require?
2. Two customers both use X. Do they collide?

<details>
<summary>Worked answers</summary>

1. 50 × 21,600 × 300 gives 324 million bytes. Confirm that clients never depend on this record alone after six hours.
2. Include the authorized customer and tenant in the key. Each customer then has an independent attempt. Enforce seat uniqueness separately across both.

</details>

## Key takeaways

A key identifies one lookup. Decide what a missing value means before using it to authorize new work.

## References

[Primary reading](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/data-modeling-blocks.html)
