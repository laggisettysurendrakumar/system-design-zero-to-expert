# Read-Through

[Previous lesson](06-cache-aside.md) · [Module index](README.md) · [Next lesson](08-write-through.md)

**Before you start.** Recall how a cache-aside miss reaches the database.

**Learning objective.** Define a loader contract for absence, failure and repeated requests.

## What it means

In **read-through caching**, the caller asks the cache interface for a value. On a miss the cache layer invokes a configured **loader**, a function that reads the source and provides the value. The caller does not separately implement that miss path.

## Why it matters

A shared loading policy gives multiple callers consistent expiry, fallback and observability. It also means the loader or cache service becomes part of the read path, so it needs resource limits and a clear authorization model.

## Everyday analogy

A help desk either answers from its folder or calls the back office and records the answer. The visitor asks in one place either way. The desk still needs the right authority and may queue if many people ask for the same difficult answer.

## Follow a booking request

1. The booking app asks the read-through interface for the public event summary.
2. If the entry is usable, the interface returns it. Otherwise its loader calls the authoritative catalog service under a short deadline.
3. Normalize keys and enforce visibility. A loader that retrieves tenant A's private data must not fill a key shared with tenant B.
4. Decide whether simultaneous misses are combined and what error or stale response, if any, is allowed when the loader fails.

## Worked example

One popular event expires while 100 callers arrive. With per-key request coalescing, the cache layer can issue one load and let the callers share the response, rather than issuing up to 100 identical source calls. If that shared call times out, all waiting callers need a bounded fallback.

## Decision walkthrough — Request catalog value

The cinema app calls a single catalog interface. Its loader finds the language-specific entry or retrieves it from the database. A missing show may justify a short negative entry. A database timeout means the answer is unknown. Returning a cached absence after a timeout could hide a valid screening. Give the loader a deadline and expose source failures separately from ordinary misses.

```mermaid
flowchart TD
  A["Request catalog value"] --> B{"Cached value present?"}
  B -->|Yes| C["Return value"]
  B -->|No| D["Invoke loader"]
  D --> E{"Valid result?"}
  E -->|Yes| C
  E -->|No| F["Distinguish missing from failed"]
```

**A second domain.** A library service loads book metadata by ISBN. If 40 callers ask for one uncached title and a loader combines their requests, one source read can satisfy all 40. Read-through by itself does not guarantee this coordination.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
cache = {}
calls = []
def get(k):
    if k not in cache:
        calls.append(k)
        cache[k] = k.upper()
    return cache[k]
print([get(k) for k in "aab"], calls)
```

Expected output

```text
['A', 'A', 'B'] ['a', 'b']
```

The caller never handles a miss. The loader runs twice for three sequential requests. In Lab 06 identify what application logic would move behind this interface. Simultaneous calls need separate coordination.

## Design tradeoffs and production signals

Choose read-through when your cache abstraction can reliably centralize loading. Choose cache-aside if different operations need tightly controlled source behavior. A generic cache server such as Redis does not automatically know your database schema or authorization checks. Observe loader duration, errors, coalescing, key cardinality, and origin load.

## Practice

Both cache-aside and read-through fill after a miss. What distinguishes them?

<details>
<summary>Worked answer</summary>

Who handles the miss. In cache-aside the application explicitly calls both cache and source. In read-through the cache interface owns that source-load step for its caller. Neither guarantees fresh data after a concurrent write.

</details>

## Interview scenario

Why can moving loading behind an interface make an incident harder to diagnose?

<details>
<summary>Worked answer</summary>

One method now hides both memory access and database work. Record loader latency, retries and failure counts so a slow source remains visible.

</details>

## What to remember

Read-through centralizes loading. Specify exactly what the loader returns when the source cannot answer.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
