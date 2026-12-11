# PACELC and architectural trade-offs

[Previous reading](../01-foundations/04-cap-theorem.md) · [Module](README.md)

**Design question** · What is the price of freshness on an ordinary day?

PACELC adds a second question to partition reasoning. During a partition (P) examine availability (A) versus consistency (C). Else (E), examine latency (L) versus consistency (C). It is a framework for describing decisions under a workload.

A librarian can check the local catalog instantly or call the central desk. In a database a local read can also be safe if a valid protocol proves freshness. Distance alone cannot classify the guarantee.

### Compare two paths

A local catalog replica answers in 4 milliseconds. An authoritative read requires a 70 millisecond round trip plus 5 milliseconds of work. For a buyer ten milliseconds after a price update, a replica lagging by one second can show the old price. Display a version and require confirmation of any change before charging.

A write that waits for remote replication may shift the delay to checkout. A local acknowledgement with asynchronous replication exposes recently acknowledged data to loss during regional failover. Measure both acknowledgement time and replication lag. Decide which operations require a single ordering and which merely need to see their own updates.

```mermaid
flowchart LR
    A["Catalog client"] --> B["Read policy"]
    B --> C["Selected replica"]
```

## Check your reasoning

At 1,000 reads per second, route 5% through the authoritative path. Compute the mean under the fixed timings and identify the slow group.

<details>
<summary>Worked solution</summary>

0.95 × 4 + 0.05 × 75 = 7.55 milliseconds. The slowest 5% still take 75 milliseconds. If those are all checkout requests, the aggregate conceals the checkout experience.

</details>

## Interview follow-up

Does a one-second average replication lag guarantee prices are at most one second old?

<details>
<summary>Compare your answer</summary>

An average permits long pauses. Check a version watermark, reject an unacceptably stale view or consult the authority when freshness is required.

</details>

[Further reading · Daniel Abadi on PACELC](https://www.cs.umd.edu/~abadi/papers/abadi-pacelc.pdf)
