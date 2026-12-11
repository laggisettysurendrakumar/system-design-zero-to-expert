# Cache Penetration

[Previous lesson](18-cache-stampede.md) · [Module index](README.md) · [Next lesson](20-cache-avalanche.md)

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

## Design tradeoffs and production signals

Choose short lifetimes for objects likely to appear soon. Treat not-found and unauthorized semantics carefully, and scope entries by visibility context when required. Watch negative hit ratio, distinct missing keys, false not-found incidents, database load, and entry growth. Do not store broad shared negative results based on a transient replica lag.

## Practice

A database timeout happened while looking up a new event. Should the app cache a “not found” marker for that event?

<details>
<summary>Worked answer</summary>

No. A timeout says the answer is unknown, not absent. Return or handle an unavailable result according to policy. Cache absence only when an authoritative result supports it.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
