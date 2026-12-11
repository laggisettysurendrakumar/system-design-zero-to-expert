# Why caching is required

[Module index](README.md) · [Next lesson](02-client-side-caching.md)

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

## Design tradeoffs and production signals

Cache repeated, costly, and tolerably stale reads. Skip cheap, rarely reused, or correctness-critical responses without an explicit freshness design. Measure hit rate by route, response time for hits and misses, eviction, age of served data, and origin throughput. Plan for cache loss and use controlled admission or request coalescing where appropriate.

## Practice

Your cache has a 99% overall hit rate, but bookings are slow. Does the metric show the cache is working for bookings?

<details>
<summary>Worked answer</summary>

No. Posters could dominate the hit rate while booking requests bypass it or contend for the database. Measure hit rates and latency separately by operation and follow the dependency that serves bookings.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
