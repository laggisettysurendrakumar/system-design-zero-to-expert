# Key-Value Databases

[Previous lesson](03-document-databases.md) · [Module index](README.md) · [Next lesson](05-graph-databases.md)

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

## Design tradeoffs and production signals

Choose key-value storage when direct lookups dominate. Read an engine's consistency, conditional-write, retention, and recovery guarantees before using it as authoritative storage. Beware of hot keys and unbounded key growth. Observe request latency, per-key or per-partition skew, expired-record handling, and backend saturation.

## Practice

The app can find each hold by ID. What must change to list holds by expiry without scanning the whole key space?

<details>
<summary>Worked answer</summary>

Add an access path keyed or indexed by expiry, such as a bounded time bucket with an order within that bucket. Maintain its consistency with the authoritative hold state and handle duplicate or late index entries.

</details>

[Primary reading](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/data-modeling-blocks.html)
