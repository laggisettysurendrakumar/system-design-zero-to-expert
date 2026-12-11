# Write-Through

[Previous lesson](07-read-through.md) · [Module index](README.md) · [Next lesson](09-write-around.md)

## What it means

In **write-through caching**, a write flows through a cache layer or coordinated write path that updates the durable source synchronously as part of handling the request. The cache is also updated according to that policy. In this lesson, success means the durable write completed; the cache outcome must still be defined.

## Why it matters

Readers can get a new value without waiting for a later cold read. The tradeoff is extra work during writes, and problems arise when one of the two systems updates but the other does not.

## Everyday analogy

A clerk files a schedule in the official office and replaces the desk copy before telling visitors it is updated. If the copy replacement fails after the office files the change, the clerk needs a policy for the old copy, not a claim that both updates were atomic.

## Follow a booking request

1. Validate and commit a public event edit to the durable store.
2. Update the cache with the committed version, and define what to do if the cache write fails: evict, bypass temporarily, or record repair.
3. Protect against out-of-order fills and writes so version 7 cannot replace version 8 after a delayed operation.
4. Confirm writes only according to the actual durability contract. A customer-facing failure after a database commit must not cause a naive duplicate operation on retry.

## Worked example

Database commit takes 30 ms, and updating the cache takes 10 ms before success can be reported. With sequential steps, the best simple estimate is 40 ms plus other overhead. That may be reasonable if a newly edited event is immediately read thousands of times; less useful for a record nobody will read again.

## Design tradeoffs and production signals

Use for frequently read changes where the additional write latency is acceptable. A database plus cache does not generally share a transaction, so plan partial failure and measure it. Track commit and cache durations separately, version mismatches, invalidation repairs, and the share of writes that ever get cache hits.

## Practice

The database committed version 8 but the cache update timed out. Can the service assume that version 8 was rolled back?

<details>
<summary>Worked answer</summary>

No. Verify durable state and treat the cache as possibly stale. Repair or bypass the copy, and make duplicate client retries safe with the original operation identity.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
