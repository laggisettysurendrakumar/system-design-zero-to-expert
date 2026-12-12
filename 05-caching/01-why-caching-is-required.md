# Why caching is required

[Module index](README.md) · [Next lesson](02-client-side-caching.md)

**Before you start.** Know what a repeated database query costs.

**Learning objective.** Calculate whether saved reads justify the lookup overhead.

## What it means

A **cache** keeps a reusable copy of data or a computed answer so the next request can be served with less work. A **hit** finds a usable copy; a **miss** must consult the original source. Caching is sometimes useful, not always required.

## Why it matters

When many people open the same event page, generating the same data repeatedly costs time and capacity. A cache can protect slow dependencies and improve latency, but every copy creates a question: how old may the answer be?

## Everyday analogy

A kiosk keeps printed show schedules on its counter instead of walking to the office for each visitor. That saves a trip. If a show is canceled, the printout can become wrong, and asking the kiosk to confirm a seat would be a different and unsafe use of the copy.

## Follow a booking request

1. Identify a repeated read such as public event metadata. Do not begin with seat claims or payment state.
2. Choose a key that includes all dimensions that affect the response, such as event ID and language. Keep private or user-specific information out of a shared cache unless its separation is verified.
3. Check the cache on read; on a miss, consult the source and store a copy under an appropriate freshness policy.
4. Define what happens when the source changes or the cache is unavailable. Do not let all misses overwhelm the source at once.

## Worked example

At 2,000 catalog reads/s with a steady 90% hit rate, about 200 reads/s reach the source if each miss is one source read and background refresh is ignored. During a cold start at 0% hits, 2,000 can reach it. If the source can handle only 400/s, warm cache metrics alone are misleading.

## Decision walkthrough — Open show schedule

A cinema serves a public schedule in 40 ms from the database. Checking Redis adds 2 ms on every request. At 90% hits, the mean is 2 + 0.1 × 40 = 6 ms. At 2% hits it rises to 41.2 ms. This simple model omits fill costs. Measure the actual distribution by endpoint before adding a network hop. If Redis fails, limit simultaneous fallbacks so a cold database can recover.

```mermaid
flowchart TD
  A["Open show schedule"] --> B{"Fresh cached schedule?"}
  B -->|Yes| C["Display schedule"]
  B -->|No| D["Fetch within origin budget"]
  D --> E{"Fetch successful?"}
  E -->|Yes| C
  E -->|No| F["Show unavailable"]
```

**A second domain.** A weather app reuses a forecast across a town. Each user’s saved addresses have less reuse and require separate permissions. Caching the public forecast first saves more shared work.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for hits in [90,2,5]:
    print(round(2+(100-hits)*40/100,1), end=" ")
```

Expected output

```text
6.0 41.2 40.0
```

Five hits per hundred just pay for checking the cache in this model. Use the lab’s cold and warm catalog calls to identify what work a hit avoids.

## Design tradeoffs and production signals

Cache repeated, costly, and tolerably stale reads. Skip cheap, rarely reused, or correctness-critical responses without an explicit freshness design. Measure hit rate by route, response time for hits and misses, eviction, age of served data, and origin throughput. Plan for cache loss and use controlled admission or request coalescing where appropriate.

## Practice

Your cache has a 99% overall hit rate, but bookings are slow. Does the metric show the cache is working for bookings?

<details>
<summary>Worked answer</summary>

No. Posters could dominate the hit rate while booking requests bypass it or contend for the database. Measure hit rates and latency separately by operation and follow the dependency that serves bookings.

</details>

## Interview scenario

Why could the average improve while checkout gets slower?

<details>
<summary>Worked answer</summary>

If many entries expire together, the burst of misses can compete with checkout for database connections. Compare slow requests with expiry times and reserve capacity for writes.

</details>

## What to remember

Estimate savings per route and test the cost of losing the cache.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
