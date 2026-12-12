# SQL vs NoSQL

[Module index](README.md) · [Next lesson](02-relational-databases.md)

**Before you start.** Recognize a table row and a JSON object.

**Learning objective.** Choose a data model from the queries and the rules that must survive simultaneous writes.

## What it means

A **database** keeps data so applications can find and change it later. **SQL** is a language commonly used with relational databases, which organize data into tables with explicit relationships. **NoSQL** is a broad label for other data models, such as documents, keys and values, graphs, and wide columns. It is not a single technology or a promise about speed or consistency.

## Why it matters

The shape of your data and your important operations affect both correctness and cost. A booking needs to keep promises such as “only one customer can hold this seat at a time.” A catalog might care more about fetching a whole event page in one read. Start with those requirements instead of choosing by popularity.

## Everyday analogy

A library could keep separate lists for books, borrowers, and loans and connect them by IDs. Or it could keep one folder containing an event and most of the details needed to display it. Both organize information. The first makes shared facts easy to update in one place; the second makes a common read convenient, but copies can go stale.

## Follow a booking request

1. List the operations: find events, read seating, claim a seat, and retrieve a customer's bookings.
2. For claiming a seat, identify the invariant: at most one current claim for each event and seat. A relational transaction with a guarded update or uniqueness rule is a straightforward starting point. A NoSQL engine can also enforce the invariant if it offers the necessary conditional writes or transactions in the chosen data model.
3. For the catalog, consider a document or a generated view containing title, venue, and performers. Specify how updates get into that view.
4. Start with one engine if it meets your needs. Adding a second introduces another migration, access policy, backup, and recovery process.

## Worked example

Imagine 2,000 catalog reads and 20 seat claims each second. These rates alone don't pick an engine. First specify the read query, expected result size, acceptable staleness, and the write conflict rule. A relational tables-and-indexes baseline might handle both. If the catalog read remains the bottleneck, measure a precomputed view before taking on a new datastore.

## Price the read path before adding a store

Suppose the cinema’s catalog page needs 4 kB of fields from a 40 kB event document. Sending full documents to the application at 2,000 reads per second moves 80 MB/s. Returning only the selected fields moves 8 MB/s before compression and protocol overhead. Either a SQL query or a document projection can reduce transfer. Measure storage reads separately because returning fewer bytes need not reduce disk work.

For seat A12, ask what happens if two buyers both see availability. A relational unique key can protect the event and seat pair. A key-value service could use a conditional create on the same pair. A plain read followed by an unconditional write allows the second buyer to replace the first. If a catalog copy falls behind, rebuild it from committed records and keep final claims on the authoritative path.

**Online shop.** A shoe and a laptop have different display attributes. A flexible object suits their product pages. Orders still need stable line items and purchase prices. Keeping attributes in a JSON column alongside relational orders may avoid operating two systems. Split only after measuring the bottleneck and planning how to recover stale copies.

```mermaid
flowchart TD
A[Identify operation] --> B{Must prevent a conflict?}
B -->|Yes| C[Define unique seat key]
C --> D{Atomic claim supported?}
D -->|No| E[Change model or engine]
D -->|Yes| F[Test competing buyers]
B -->|Display only| G[Measure selected fields]
G --> H[Set freshness budget]
```

## Experiment — Compare replacement with a conditional claim

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
key = (7, "A12")
for guarded in [False, True]:
    claims = {}
    replies = []
    for buyer in ["A", "B"]:
        if guarded and key in claims:
            replies.append("taken")
            continue
        claims[key] = buyer
        replies.append("ok")
    print(replies, claims[key])
```

Expected output

```text
['ok', 'ok'] B
['ok', 'taken'] A
```

Both versions finish with one record. Only the guarded version gives one success. Count promises made to users as well as records left behind. The loop serializes the decisions for teaching. A separate existence check and write across real clients would race. Use an atomic database operation.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Follow the two sessions and mark when a buyer’s observation can become stale. Identify where the final guarded write belongs.

## Design tradeoffs and production signals

Compare actual query shapes, guarantees, and operational costs. Relational engines can store flexible fields, and some NoSQL engines support schema validation and transactions. Neither label tells you how a replica behaves or whether an operation can span partitions. Measure query tail latency, write conflicts, replication delay, and restore time under realistic workloads.

## Practice

Your catalog team expects event attributes to vary by event type, but the booking team needs strict seat ownership. Must the teams use two databases?

<details>
<summary>Worked answer</summary>

No. Start by checking whether a relational engine can store flexible catalog attributes while enforcing ownership on its structured tables. Split only if performance, ownership, scale, or recovery requirements justify the extra moving parts.

</details>

## Interview scenarios

1. A projection refreshes every 30 seconds. Can it guarantee a five-second freshness target?
2. Does a 100 to 1 read-to-write ratio justify a second database?

<details>
<summary>Worked answers</summary>

1. No. A change just after refresh waits almost 30 seconds plus processing. Shorten the interval or propagate changes and monitor actual lag.
2. The ratio hides query cost, conflicts and latency. Benchmark selected fields and indexed lookups first. Include recovery time and synchronization costs in any comparison.

</details>

## Key takeaways

Start with the promise made to the buyer. Test the conflict rule and the cost of each important query separately.

## References

[Primary reading](https://www.postgresql.org/docs/current/tutorial.html)
