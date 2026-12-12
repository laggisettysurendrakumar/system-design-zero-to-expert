# Memcached

[Previous lesson](15-redis.md) · [Module index](README.md) · [Next lesson](17-distributed-caching.md)

**Before you start.** Understand serialization and ordinary cache misses.

**Learning objective.** Handle volatile Memcached entries and choose a safe response to concurrent refreshes.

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

## Decision walkthrough — Refresh legend

A cinema stores a public seat-map legend as serialized bytes. Two workers read the same entry and receive the same comparison token. The first publishes a new legend, which changes the token. A conditional replacement by the second worker should fail. Reload the latest source before attempting another update. A token protects that item while present. Eviction can remove it entirely, so retain the authoritative legend elsewhere.

```mermaid
flowchart TD
  A["Refresh legend"] --> B{"Comparison token current?"}
  B -->|Yes| C["Publish conditional replacement"]
  B -->|No| D["Read latest source"]
  D --> E{"Fresh add or replacement succeeds?"}
  E -->|Yes| C
  E -->|No| F["Leave cache cold"]
```

**A second domain.** A travel site stores 25,000 hotel summaries averaging 4 kB. The 100 MB payload estimate excludes allocation overhead. Different object sizes can pressure one allocation class more than others. Compare eviction patterns by size before increasing the overall budget.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
token = 5
for observed in [5,5,6]:
    accepted = observed == token
    token += int(accepted)
    print(accepted, end=" ")
```

Expected output

```text
True False True
```

This models compare-and-swap. Treat actual tokens as opaque values supplied by the server. Lab 06 uses Redis. Reuse its catalog miss workflow to identify what a Memcached adapter would need to implement, including expiry and decoding.

## Design tradeoffs and production signals

Choose Memcached for simple, disposable values. If you need rich data structures or different persistence options, compare alternatives and verify what the full deployment guarantees. Watch hits, evictions by relevant item sizes, timeouts, key remapping, and recovery origin load. No cache topology removes the need for a source fallback.

## Practice

Should a purchase confirmation exist only as a Memcached entry with a one-day expiry?

<details>
<summary>Worked answer</summary>

No. It could vanish before that expiry due to restart or eviction. Put the confirmation in durable authoritative storage; use Memcached only for a copy if the access and freshness rules allow it.

</details>

## Interview scenario

After a restart all legends are missing. Should the site return no available seats?

<details>
<summary>Worked answer</summary>

No. A missing legend says nothing about inventory. Fetch the public legend under a bounded concurrency limit and keep booking decisions on the inventory service.

</details>

## What to remember

A cache item can disappear at any time. Conditional replacement protects an edit, while the source enables reconstruction.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://docs.memcached.org/)
