# PACELC and architectural trade-offs

[Previous reading](../01-foundations/04-cap-theorem.md) · [Module](README.md)

## What it means

**PACELC** is a framework for reasoning about systems with multiple copies of data. Read the name in two parts. **If there is a partition (P)**, how does the operation trade availability (A) against consistency (C)? **Else (E)**, when the network is working, how does it trade latency (L) against consistency (C)? Here latency is waiting time and consistency describes which updates a read is guaranteed to see.

## Why it matters

A healthy network still takes time to carry a message. Before confirming a write or returning a read, a service may need another replica to respond. That coordination can make a stronger promise possible and can add time to the operation. PACELC helps you explain who waits, what guarantee that wait buys and when an older answer would be acceptable.

## Apply the concept

**What is the price of freshness on an ordinary day?**

A librarian can check the local catalog instantly or call the central desk. In a database a local read can also be safe if a valid protocol proves freshness. Distance alone cannot classify the guarantee.

### Compare two paths

A local catalog replica answers in 4 milliseconds. An authoritative read requires a 70 millisecond round trip plus 5 milliseconds of work. For a buyer ten milliseconds after a price update, a replica lagging by one second can show the old price. Display a version and require confirmation of any change before charging.

A write that waits for remote replication may shift the delay to checkout. A local acknowledgement with asynchronous replication exposes recently acknowledged data to loss during regional failover. Measure both acknowledgement time and replication lag. Decide which operations require a single ordering and which merely need to see their own updates.

```mermaid
flowchart LR
    A["Catalog client"] --> B["Read policy"]
    B --> C["Selected replica"]
```

## Two reads in a delivery app

A customer reads a courier’s last recorded location. Suppose a nearby copy answers in 5 ms and may trail the tracking service by three seconds. “Updated 3 seconds ago” can still help someone meet a courier. The same customer then changes the delivery address. Showing the previous address immediately after confirming that edit may cause them to submit it twice.

| Condition | Location screen | Address confirmation |
| --- | --- | --- |
| Regions connected | Serve a timestamped nearby reading. | Return the committed address and version. Route a follow-up read to a copy that has reached that version. |
| Regions disconnected | Display the last known position with its age. | If the authoritative region is unreachable, show a pending edit only if the product supports later reconciliation. |

Following one user’s own edit is called **read-your-writes**. Other users may still see older copies. This intermediate guarantee often explains a design more precisely than a single label for the database.

**Make a prediction.** Could returning the new address directly from the write response solve all freshness problems?

<details>
<summary>Compare your reasoning</summary>

It fixes the immediate confirmation screen. A refresh or a second device may read another copy. Carry forward the required version or specify the weaker behavior to the user.

</details>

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
