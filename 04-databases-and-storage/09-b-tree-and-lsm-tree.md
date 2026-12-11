# B-Tree and LSM Tree fundamentals

[Previous lesson](08-indexing.md) · [Module index](README.md) · [Next lesson](10-database-replication.md)

## What it means

A **B-tree** keeps keys in sorted pages organized as a branching search tree. Lookup follows a small number of branches to the right page. A **log-structured merge tree (LSM tree)** typically buffers writes in memory, flushes sorted runs to storage, and merges them later through **compaction**. These are storage designs, not SQL versus NoSQL categories.

## Why it matters

The structures shift work between reads, writes, and background maintenance. A booking database that needs predictable point lookups may react differently to load than an activity store that absorbs sustained batches of new records.

## Everyday analogy

A B-tree is like a sorted binder with tabs and dividers; you find the right section and update it. An LSM tree is like sorting a new stack of cards separately, then merging stacks later. During lookup you may need to search multiple stacks, and merging takes time even after the initial write appears finished.

## Follow a booking request

1. A booking lookup on an indexed seat finds the path through ordered B-tree pages. Inserting a key may split a full page. The engine may also append a recovery log; a B-tree is not the absence of logging.
2. In a typical LSM activity store, updates enter a recovery log and an in-memory sorted structure. A flush writes a sorted run to disk.
3. A lookup may search multiple levels or runs. A Bloom filter is a compact hint that can tell the engine a run definitely does not contain a key, while a positive answer can still be wrong.
4. Compaction merges runs, handles older values, and eventually removes safe-to-drop deletion markers. Its background work competes for storage bandwidth.

## Worked example

Suppose an LSM workload accepts 10 GB of logical new values per hour, but measurement shows the engine writes 40 GB/h to storage, including flushes and compaction under the chosen metric. That's 4× write amplification by that definition. A busy disk or growing compaction backlog may then hurt tail latency even if the ingest path looks fast at first.

## Design tradeoffs and production signals

Benchmark point reads, range scans, updates, and deletes with real skew and database size. B-trees can be a good fit for page-oriented ordered reads; LSM engines often benefit from sequential writes but compaction configuration matters. Monitor read/write amplification, cache hit rates, disk utilization, compaction backlog, and latency during maintenance. Compare the whole engine, not a diagram of one structure.

## Practice

Your LSM store's write tests look great for five minutes, then latencies climb steadily. What should you check before comparing it with the B-tree system?

<details>
<summary>Worked answer</summary>

Check whether buffers were filling and background compaction could not keep up. Run a long enough benchmark to reach stable flush and compaction behavior, and include disk bandwidth and background work in the comparison.

</details>

[Primary reading](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
