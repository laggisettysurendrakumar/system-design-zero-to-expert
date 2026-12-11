# Search Engine

[Previous case](07-video-streaming-system.md) · [Case index](README.md) · [Next case](09-distributed-web-crawler.md)

## What we are building

A search service finds relevant documents from a provided corpus. An **inverted index** maps terms to documents containing them, avoiding a complete scan for each query. A **ranking** step orders candidates.

## Scope and promises

Start with authorized public event pages and venue guides, keyword search and filters. Assume 5 million documents, 2,000 query requests/s at peak, updates visible within 60 seconds on average under normal operation, and p95 search under 250 ms in-region. Indexing and queries are independent workload paths.

## Size the first version

At roughly 2 KB of selected source text per document, logical text is about 10 GB before index structures, metadata or replicas. Measure actual index size after tokenization and filters; source bytes alone are not a reliable sizing factor.

## API and stored state

`GET /search?q=...&city=...&after=...` returns a stable result window. Ingestion accepts authorized document ID, version, individual access metadata, and deleted state. Keep authoritative records separate from index copies, with an explicit removal path.

## Follow the request

1. Parse and normalize documents from approved sources and tokenize searchable fields.
2. Update an inverted index by stable document ID and gap-safe version. Mark deletions so delayed updates don't revive them.
3. Retrieve candidates, apply filters and access checks, and rank. Record why certain queries are slow or have no results.
4. Rebuild into a new index version, compare representative results, then switch readers with a compatible fallback.

## Failure and recovery

An organizer removes an event page. The index still returns the title for a minute. If immediate removal is contractual, enforce a current deletion/access check at query or rendering time and separately repair index visibility. Track source-to-index lag, stale-result incidents and tail latency by query.

## Tradeoffs and production signals

Keyword search is an interpretable starting point; add semantic ranking only after baseline evaluation. More shards distribute search but add merge and fan-out costs. Use a judged query set and user outcome signals rather than click-through alone. Keep query telemetry appropriately private.

## Practice

Adding shards halves indexing CPU per shard but p95 search rises. What should you examine?

<details>
<summary>Worked answer</summary>

Look at shard fan-out, slowest shard time and merge work. More shards can make each query wait on more components even though the indexing work is better distributed.

</details>

[Further reading](https://www.elastic.co/guide/en/elasticsearch/reference/current/near-real-time.html)
