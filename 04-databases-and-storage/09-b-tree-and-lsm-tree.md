# B-Tree and LSM Tree fundamentals

[Previous lesson](08-indexing.md) · [Module index](README.md) · [Next lesson](10-database-replication.md)

**Before you start.** Recall how an ordered index finds a key.

**Learning objective.** Trace a cancellation through two storage layouts and estimate the cost of rewriting data.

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

## Why can a deleted hold reappear?

Imagine looking up hold H7 at the cinema. In a simplified B-tree, a root page points to the child covering H1 through H9. A leaf page identifies H7. With 100 children per internal page and 100 entries per leaf, a full three-level tree could address 100 × 100 × 100 entries. Cached upper pages can make a lookup cheaper than three physical reads. Fetching the actual row may cost another read.

In a log-structured merge tree, an older sorted file may still contain H7 after cancellation. A newer record called a **tombstone** says the key was deleted. A reader that finds this marker must respect it. A merge that discards the marker while an older value remains visible can accidentally restore the hold. Dropping it safely requires accounting for older versions and any readers that still need them.

At 40 GB/h of required writes, a device budget of 32 GB/h leaves an 8 GB/h shortfall under the same measurement assumptions. Reduce intake or add throughput while the engine catches up. Track pending merge work and read latency during recovery.

**Sensor archive.** A fleet uploads readings in batches. Sorted files can absorb batches efficiently, but a dashboard scanning yesterday’s readings may merge several overlapping files. Benchmark both ingestion and dashboard requests through a full maintenance cycle.

```mermaid
flowchart TD
A[Look up H7] --> B{Layout?}
B -->|B-tree| C[Follow page boundaries]
C --> D[Inspect leaf entry]
B -->|LSM| E[Resolve newest visible record]
E --> F{Deletion marker?}
F -->|Yes| G[Return absent]
F -->|No| H[Return visible value if present]
```

## Experiment — Keep a deletion visible

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
old = {"H7": "held", "H8": "held"}
recent = {"H7": None}
def lookup(files):
    for file in files:
        if "H7" in file:
            return file["H7"]
print(lookup([recent, old]))
print(lookup([{}, old]))
merged = {**old, **recent}
print(lookup([merged]))
```

Expected output

```text
None
held
None
```

The middle lookup simulates losing the deletion marker before replacing the older file. The final merge applies the newer value last. The model assumes strictly ordered generations and no snapshots. Real engines track versions and must recover a complete file set after interruption.

**[C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md)** — Find the ordered index in the query plan. Identify what that plan tells you about row access and which extra measurements you would need for write amplification.

## Design tradeoffs and production signals

Benchmark point reads, range scans, updates, and deletes with real skew and database size. B-trees can be a good fit for page-oriented ordered reads; LSM engines often benefit from sequential writes but compaction configuration matters. Monitor read/write amplification, cache hit rates, disk utilization, compaction backlog, and latency during maintenance. Compare the whole engine, not a diagram of one structure.

## Practice

Your LSM store's write tests look great for five minutes, then latencies climb steadily. What should you check before comparing it with the B-tree system?

<details>
<summary>Worked answer</summary>

Check whether buffers were filling and background compaction could not keep up. Run a long enough benchmark to reach stable flush and compaction behavior, and include disk bandwidth and background work in the comparison.

</details>

## Interview scenarios

1. At the measured amplification, how much logical input fits a 32 GB/h budget?
2. A ten-minute benchmark favors the LSM engine. What would you ask before choosing it?

<details>
<summary>Worked answers</summary>

1. Divide 32 by four to obtain 8 GB/h if amplification stays constant. Leave room for bursts and other disk users.
2. Check whether files had accumulated enough to trigger large merges. Repeat with updates, deletes and concurrent range reads. Compare high-percentile latency and outstanding maintenance work.

</details>

## Key takeaways

Track how many pages or versions a read must examine and how many physical bytes each logical change creates.

## References

[Primary reading](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
