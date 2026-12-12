# Application caching

[Previous lesson](03-cdn-caching.md) · [Module index](README.md) · [Next lesson](05-database-caching.md)

**Before you start.** Know that separate application processes have independent memory.

**Learning objective.** Decide whether to keep a value in process or share it across replicas.

## What it means

**Application caching** keeps reusable data in or near the application. An **in-process cache** uses the memory of one running app instance. A **shared cache** is a separate service that multiple instances can access.

## Why it matters

The app can skip repeated database reads or expensive calculations. Where the cache lives determines how fast it is, who can reuse a copy, and whether two instances can return different versions.

## Everyday analogy

A cinema clerk keeps frequently used prices at their desk. Every clerk having a copy is fast but hard to update together. A price board shared by all desks is easier to coordinate, but accessing it takes a trip and it can fail.

## Follow a booking request

1. Cache the public event summary by event ID and language; include the tenant if the same ID can exist in more than one tenant.
2. On a local hit, return the snapshot only if its age is acceptable. On a miss, consult the source or a shared cache, and protect the source from overlapping fills.
3. When the event changes, invalidate the appropriate copies or expire them within the product's freshness budget.
4. Avoid caching mutable objects by reference if one request can accidentally change them for later requests. Keep seat confirmation on the authoritative path.

## Worked example

Ten app instances each keep 10,000 entries averaging 2 KB. The payload alone is about 200 MB across the fleet, before key and object overhead. A shared cache can reduce duplication, but adds network latency and operating cost. Measure the actual reuse across instances before migrating.

## Decision walkthrough — Load event summary

A cinema runs eight API processes. Each keeps 5,000 summaries of 4 kB apiece. That is 20 MB per process and 160 MB of payload overall. A local hit avoids a network trip but each process can hold a different generation. When a show moves rooms, broadcast the new generation and retain a short expiry for workers that miss the message. Confirm the room from the booking record before printing a ticket.

```mermaid
flowchart TD
  A["Load event summary"] --> B{"Local generation current?"}
  B -->|Yes| C["Return local value"]
  B -->|No| D["Read shared version"]
  D --> E{"Fresh value obtained?"}
  E -->|Yes| C
  E -->|No| F["Fetch authoritative summary"]
```

**A second domain.** A translation service keeps immutable language dictionaries in memory. Rolling out a new dictionary under a versioned name lets old and new workers finish requests consistently without rewriting an active dictionary.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
workers = [3]*8
for i in range(7):
    workers[i] = 4
print(workers.count(3), sum(v==4 for v in workers))
```

Expected output

```text
1 7
```

One worker missed the refresh. With uniform random routing, about one in eight visits can see old data. Compare with the shared Redis lookup in Lab 06.

## Design tradeoffs and production signals

Choose local caching for very hot, small, safely stale values. Choose shared caching for better reuse or centralized invalidation, while accepting a network dependency and extra failure paths. Track hit rate per instance, memory and evictions, response age, and database load after restarts and scale-out.

## Practice

Why might a deployment cause a database spike even though the app's cache worked yesterday?

<details>
<summary>Worked answer</summary>

New processes start with cold in-memory caches and old warm processes may be drained. Slow the rollout or protect the origin with bounded fills; prewarm only if doing so won't create the same spike.

</details>

## Interview scenario

Why might one customer see the room change back and forth?

<details>
<summary>Worked answer</summary>

Requests can alternate between local caches. Trace process IDs and returned generations. Require a minimum version after an edit or bypass stale local copies.

</details>

## What to remember

Budget memory across the fleet and design recovery for missed refreshes.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
