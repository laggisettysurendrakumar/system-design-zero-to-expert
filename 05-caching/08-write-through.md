# Write-Through

[Previous lesson](07-read-through.md) · [Module index](README.md) · [Next lesson](09-write-around.md)

**Before you start.** Understand a durable commit and a cache update.

**Learning objective.** State what an edit acknowledgment promises when two stores are involved.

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

## Decision walkthrough — Submit edit

An operator corrects the cinema’s start time. The durable update commits as version 12 but Redis times out. Under a contract requiring both writes before full success, return a pending refresh status and retain a repair job. Retrying the operation by ID should discover the existing commit. Do not apply the edit twice. A source-first implementation must also stop late version 11 repairs from replacing 12.

```mermaid
flowchart TD
  A["Submit edit"] --> B{"Both writes confirmed?"}
  B -->|Yes| C["Acknowledge full success"]
  B -->|No| D["Inspect committed version"]
  D --> E{"Repair confirmed?"}
  E -->|Yes| C
  E -->|No| F["Keep operation pending"]
```

**A second domain.** A product catalog writes prices in 12 ms and updates its cache in another 4 ms. Sequential completion takes 16 ms before network overhead. Validate checkout against the authoritative price while a refresh is pending.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
source = 12
cached = 11
for available in [False,True]:
    if available:
        cached = max(cached,source)
    print(cached==source, end=" ")
```

Expected output

```text
False True
```

The model uses increasing versions, not increasing prices. Compare this edit path with Lab 06, where the cache is populated by a reader. A real repair needs an atomic version check.

## Design tradeoffs and production signals

Use for frequently read changes where the additional write latency is acceptable. A database plus cache does not generally share a transaction, so plan partial failure and measure it. Track commit and cache durations separately, version mismatches, invalidation repairs, and the share of writes that ever get cache hits.

## Practice

The database committed version 8 but the cache update timed out. Can the service assume that version 8 was rolled back?

<details>
<summary>Worked answer</summary>

No. Verify durable state and treat the cache as possibly stale. Repair or bypass the copy, and make duplicate client retries safe with the original operation identity.

</details>

## Interview scenario

Does waiting for two successful responses create one atomic transaction?

<details>
<summary>Worked answer</summary>

No. A crash between writes leaves partial state. Persist repair intent with the source update and reconcile pending versions after restart.

</details>

## What to remember

Describe the acknowledgment contract and the recovery action for each partial result.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
