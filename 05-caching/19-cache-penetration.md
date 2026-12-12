# Cache Penetration

[Previous lesson](18-cache-stampede.md) · [Module index](README.md) · [Next lesson](20-cache-avalanche.md)

**Before you start.** Distinguish an absent record from a failed query.

**Learning objective.** Reduce repeated lookups for genuinely missing data without hiding newly created events.

## What it means

**Cache penetration** in this lesson means repeated reads for records that do not exist pass through a cache because there is no positive value to reuse. **Negative caching** stores a short-lived known absence, not a fake record.

## Why it matters

Even normal client behavior around retired events or outdated links can send repeated checks to the origin. Giving trusted absence a short cache lifetime can lower the cost, but a newly created record should not stay hidden behind an old cached “not found.”

## Everyday analogy

Visitors keep asking if a canceled show moved to another room. The desk can note that it does not exist instead of calling the office every time. When the show is reinstated, the note needs to expire or be removed.

## Follow a booking request

1. Validate event ID format before doing a lookup, and apply the route’s normal authorization rules.
2. For a trusted absence the caller is allowed to observe, optionally cache a separate not-found marker for a short time.
3. Never classify a timeout, access denial, or temporary backend error as proof the record does not exist.
4. Invalidate absence on creation where freshness requires it. Use capacity limits and origin admission controls if many distinct misses would make the negative cache itself expensive.

## Worked example

One removed show receives 100 reads/s. With no negative entry, each may query the database. A 10-second absence marker can reduce repeated lookups sharply, with a possible stale absence for up to the marker lifetime unless creation invalidates it. If every request names a different key, the same policy gets little reuse.

## Decision walkthrough — Check event ID

A cinema app repeatedly requests a retired event. Every lookup misses the cache and returns absent from the catalog. Cache a short-lived marker only after an authoritative absence. If an event is created with that ID, invalidate the marker. A timeout must remain an error because the event might exist. A 10-second marker can hide a newly created show for nearly ten seconds if the invalidation fails.

```mermaid
flowchart TD
  A["Check event ID"] --> B{"Known absent and fresh?"}
  B -->|Yes| C["Return absence"]
  B -->|No| D["Query authorized source"]
  D --> E{"Confirmed absent?"}
  E -->|Yes| C
  E -->|No| F["Return actual value or transient error"]
```

**A second domain.** A library receives 300 searches per minute for one withdrawn ISBN. With steady traffic and a 10-second absence marker, about six source lookups per minute suffice. Three hundred distinct missing ISBNs would see little reuse.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
expiry = -1
calls = []
for t in [0,1,2,9,10,11,20]:
    if t >= expiry:
        calls.append(t)
        expiry = t+10
print(calls)
```

Expected output

```text
[0, 10, 20]
```

Every lookup is for the same missing ID. Rechecking at the exact deadline prevents indefinite suppression. In Lab 06 distinguish an absent cache entry from an explicit cached negative result.

## Design tradeoffs and production signals

Choose short lifetimes for objects likely to appear soon. Treat not-found and unauthorized semantics carefully, and scope entries by visibility context when required. Watch negative hit ratio, distinct missing keys, false not-found incidents, database load, and entry growth. Do not store broad shared negative results based on a transient replica lag.

## Practice

A database timeout happened while looking up a new event. Should the app cache a “not found” marker for that event?

<details>
<summary>Worked answer</summary>

No. A timeout says the answer is unknown, not absent. Return or handle an unavailable result according to policy. Cache absence only when an authoritative result supports it.

</details>

## Interview scenario

Why could a tenant see another tenant’s missing result?

<details>
<summary>Worked answer</summary>

A shared marker keyed only by local ID conflates catalogs. Include the catalog scope, check authorization independently and avoid sharing permission-dependent failures.

</details>

## What to remember

Cache only confirmed absence. Keep the marker short-lived and repair it when the record appears.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
