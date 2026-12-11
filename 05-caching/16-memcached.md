# Memcached

[Previous lesson](15-redis.md) · [Module index](README.md) · [Next lesson](17-distributed-caching.md)

## What it means

**Memcached** is an in-memory key-value cache for reusable values. Applications typically use simple get, set, delete and expiry operations. A group of Memcached servers is ordinarily managed by a client or routing layer that selects which server holds a key.

## Why it matters

It can be a good fit when the need is simple shared caching, without relying on a cache to be a database. Its contents can disappear after restart or eviction, so the app must be able to rebuild them.

## Everyday analogy

A row of labeled lockers holds photocopies. If one locker goes missing, staff make the copy again from the office. The lockers are storage for duplicates, not the only place customer receipts exist.

## Follow a booking request

1. Serialize a public seat-map legend under a stable key.
2. Route the key to the intended cache node. On miss or timeout, fetch the source under a bounded deadline, then store an expendable copy.
3. Choose appropriate item sizes and observe memory behavior for the server configuration.
4. Test what losing or replacing a node does to key mapping and origin traffic. Don't expose the cache directly as a public service.

## Worked example

With four equal cache nodes and a stable evenly distributed mapping, losing one node makes about a quarter of stored entries unavailable initially, under the mapping assumptions. Traffic impact can be bigger if that node held disproportionately popular keys or if the client remaps most keys on membership changes.

## Design tradeoffs and production signals

Choose Memcached for simple, disposable values. If you need rich data structures or different persistence options, compare alternatives and verify what the full deployment guarantees. Watch hits, evictions by relevant item sizes, timeouts, key remapping, and recovery origin load. No cache topology removes the need for a source fallback.

## Practice

Should a purchase confirmation exist only as a Memcached entry with a one-day expiry?

<details>
<summary>Worked answer</summary>

No. It could vanish before that expiry due to restart or eviction. Put the confirmation in durable authoritative storage; use Memcached only for a copy if the access and freshness rules allow it.

</details>

[Primary reading](https://docs.memcached.org/)
