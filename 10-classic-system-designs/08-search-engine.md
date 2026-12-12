# Search Engine

[Previous case](07-video-streaming-system.md) · [Case index](README.md) · [Next case](09-distributed-web-crawler.md)

**Before you start.** Know how an index speeds up lookup and how a version identifies an edit.

**Learning objective.** Design a search path that returns useful ranked matches while enforcing current visibility.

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

## High-level design (HLD)

An ingestion worker reads authorized event changes, extracts terms and updates a searchable index. An inverted index maps each term to a list of matching document IDs. The query service finds candidate IDs, scores matches, applies current access rules and returns a page. A missing permission decision must not expose a private title. Keep indexing work on a separate queue so a bulk import cannot consume all query workers.

```mermaid
flowchart TD
  A["Search client"] --> B["Query coordinator"]
  B --> C["Current visibility store"]
  B --> D["Index partitions"]
  D --> E["Candidate ranking"]
  E --> F["Authorized result page"]
```

## Low-level design (LLD) and data model

Store Document(id, version, city, audience, deleted) at the source. Build Posting(term, documentId, termFrequency) and indexed city fields for filtering. For each change compare its version with the latest indexed version, including deletion markers. A query cursor carries the index generation, last score and document ID. Recheck visibility even with a pinned generation. If the generation expires, offer a fresh search instead of silently mixing rankings.

## Cinema walkthrough

1. A cinema lists a Telugu film in Hyderabad. The indexer associates its ID with normalized title terms and the city filter.
2. A buyer searches for the title. The query service ranks matching IDs, checks visibility and returns the first page.
3. The organizer withdraws the show before page two. Filter it immediately using current state and repair the delayed index separately.

**Compare another domain.** A university searches course descriptions. A discontinued course may remain useful in a historical catalog, unlike a removed private document. Model historical availability separately from current enrollment eligibility.

## Cost model and scaling stages

At 2,000 queries per second, a six-partition fan-out generates up to 12,000 partition requests per second. If each returns 20 candidates of 64 bytes, that is about 15.36 MB/s of internal result traffic. At a hypothetical 0.20 units per million partition requests, a peak hour costs 8.64 units in query operations before storage.

1. **Start.** Start with a single searchable index and record slow queries, missing results and update lag.
2. **Scale.** Add read replicas when query capacity saturates. Split the index when size or rebuild time demands it and measure the slowest partition.
3. **Recover.** Build a replacement generation from source records, replay intervening edits and compare representative searches before switching the active generation.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
postings = {"film":{1,2,3},"telugu":{2,3,4}}
city = {1,2,3}
withdrawn = {2}
candidates = postings["film"] & postings["telugu"] & city
print(sorted(candidates), sorted(candidates-withdrawn))
```

Expected output

```text
[2, 3] [3]
```

The intersection finds both candidates. The current withdrawal removes document 2 before display. Lab 08 shows structured index access. Compare its ordered customer lookup with intersecting separate term lists here.

## Tradeoffs and production signals

Keyword search is an interpretable starting point; add semantic ranking only after baseline evaluation. More shards distribute search but add merge and fan-out costs. Use a judged query set and user outcome signals rather than click-through alone. Keep query telemetry appropriately private.

## Practice

Adding shards halves indexing CPU per shard but p95 search rises. What should you examine?

<details>
<summary>Worked answer</summary>

Look at shard fan-out, slowest shard time and merge work. More shards can make each query wait on more components even though the indexing work is better distributed.

</details>

## Interview scenario

One partition takes 400 ms against a 250 ms search target. Can you return other results?

<details>
<summary>Worked answer</summary>

Define whether partial results are acceptable. If so, label them, preserve access checks and avoid a cursor that silently skips missing candidates. Otherwise return an explicit temporary failure and isolate the slow partition.

</details>

## What to remember

Separate candidate retrieval from permission to display. Measure indexing freshness and query latency independently.

## Further reading and practice

[C# lab — postgres indexing](../hands-on-labs/csharp/08-postgres-indexing/README.md)

[Further reading](https://www.elastic.co/guide/en/elasticsearch/reference/current/near-real-time.html)
