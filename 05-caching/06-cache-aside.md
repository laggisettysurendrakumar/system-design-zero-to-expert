# Cache-Aside

[Previous lesson](05-database-caching.md) · [Module index](README.md) · [Next lesson](07-read-through.md)

**Before you start.** Distinguish the durable source from a replaceable copy.

**Learning objective.** Trace who fills a missing entry and prevent an old fill from undoing an edit.

## What it means

With **cache-aside**, application code checks the cache first and loads the source itself on a miss. It then places a copy in the cache. The source remains authoritative; the cache can be rebuilt.

## Why it matters

It is simple to introduce and fills only data that readers actually use. The app must own misses, freshness, and failure handling rather than assuming that a cache store knows how to fetch data.

## Everyday analogy

A clerk looks for a printed event sheet in a drawer. If it is missing, they get one from the office and file a copy. If the office changes the schedule while the clerk carries an old sheet back, the old sheet can be filed after the update.

## Follow a booking request

1. Read the catalog cache by event ID and language.
2. On a miss, read the authoritative store and fill the cache with the chosen lifetime, ideally combining concurrent fills for the same key.
3. For a write, commit the change in the authoritative store before deleting the cached copy. Deleting first can let another reader refill from the still-old source.
4. Even with that ordering, an already-running reader can refill stale data afterward. Use versions or a generation fence when late fills are unacceptable.

## Worked example

A misses and reads version 7. B commits version 8 and invalidates the cache. A is delayed and fills version 7 after that invalidation. A short TTL limits the stale item's lifetime from its late insertion; it doesn't eliminate the race. Reject the old generation on fill or bypass the cache for strict freshness.

## Decision walkthrough — Load public summary

A cinema worker misses the Telugu summary and reads version 7. Before it fills Redis, an editor commits version 8 and removes the old key. An unconditional fill can now restore version 7. Keep a generation marker that survives deletion and compare it atomically when publishing. If the marker advanced, discard the result and reload. A plain check followed by a separate write still races.

```mermaid
flowchart TD
  A["Load public summary"] --> B{"Fresh hit?"}
  B -->|Yes| C["Return summary"]
  B -->|No| D["Fetch source version"]
  D --> E{"Generation still valid?"}
  E -->|Yes| C
  E -->|No| F["Discard and reload"]
```

**A second domain.** A flight search service can reuse airport descriptions while fetching ticket inventory from the live system. At 500 searches per second with 96% description hits, only 20 description reads per second reach the source under normal conditions.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
generation = 7
fetched = generation
generation += 1
cache = {}
if fetched == generation:
    cache["event"] = fetched
print(cache, generation)
```

Expected output

```text
{} 8
```

The missing entry forces another read instead of resurrecting seven. Remove the generation increment to model a normal fill. Locate the equivalent source read and cache write in Lab 06.

## Design tradeoffs and production signals

Use cache-aside when demand-driven fill and app-controlled behavior fit. Document how writes invalidate, how store failures affect requests, and what the source can withstand on mass misses. Observe hit/miss latency, coalesced fills, fill failures, and source/cache version mismatches.

## Practice

Why is “write database, then delete cache” helpful but not enough to guarantee fresh reads?

<details>
<summary>Worked answer</summary>

It avoids a simple pre-commit refill, but a reader may have loaded the old value before the commit and write it into the cache afterward. Stronger requirements need version-aware coordination or an authoritative read.

</details>

## Interview scenario

What if the source returns a value but Redis rejects the fill?

<details>
<summary>Worked answer</summary>

Return the authorized source result if valid, record the failed fill and bound repeated fallback traffic. Avoid turning a cache outage into an unlimited database load.

</details>

## What to remember

The application owns cache-aside misses, including races and unsuccessful fills.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
