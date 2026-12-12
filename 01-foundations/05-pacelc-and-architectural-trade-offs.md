# PACELC and architectural trade-offs

[Previous reading](../01-foundations/04-cap-theorem.md) · [Module](README.md)

**Learning goal** · Decide where to pay for coordination and describe the freshness each user action actually requires.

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
flowchart TD
    Q[Read after edit] --> L{Local revision sufficient?}
    L -->|Yes| R[Return address]
    L -->|No| A{Authority reachable?}
    A -->|Yes| C[Read committed revision]
    A -->|No| P[Show pending status]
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

## Choose the promise before choosing the replica

A buyer corrects an address. The authoritative service confirms revision 42. A nearby copy still holds revision 41. The browser records 42 as the earliest acceptable revision for this buyer’s next read. That small piece of information changes the routing decision.

| Local state | Required revision | Action | User impact |
| --- | ---: | --- | --- |
| 42 | 42 | Respond locally | Fast read |
| 41 | 42 | Wait briefly or ask the authority | Extra delay |
| 41 and the authority is unreachable | 42 | Show a pending state or delay the read | Cannot confirm freshness |
| 41 | No freshness constraint | Return a dated view if allowed | May display old data |

Suppose the local check takes 4 ms. A fallback adds 75 ms and occurs on 5% of reads. The mean is 4 + 0.05 × 75 = 7.75 ms. This differs from the earlier 7.55 ms because every request pays for a local check before fallback. Draw the steps before averaging costs.

A revision number is useful only within an agreed history. Here each address has a single ordered sequence of revisions. Two independent writers that can both create revision 42 would need a stronger conflict policy.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
def route(local, required, connected):
    if local >= required:
        return "local"
    return "authority" if connected else "pending"

assert route(42, 42, False) == "local"
assert route(41, 42, True) == "authority"
print(route(41, 42, False))
```

<details>
<summary>Expected result and experiment</summary>

```text
pending
```

Raise the local revision to 42 while the link stays down. The client can see its own update. It still lacks evidence about later edits on other devices.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/10-postgres-replication/README.md).** Observe a replicated update. Write down the difference between the time a primary accepts the write and the time another connection can read it on the follower.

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

## Design review

**Can every local read be called eventually consistent?**

<details>
<summary>Worked answer</summary>

A local copy can sometimes prove it holds an authoritative version under a particular protocol. Ask what evidence supports the read and how long it is valid.

</details>

**Who pays if every write waits for a distant replica?**

<details>
<summary>Worked answer</summary>

Writers pay the extra coordination delay. Read behavior still depends on which replicas acknowledged, when the update became visible and how readers choose a copy.

</details>

[Continue to Back-of-the-envelope estimation](06-back-of-the-envelope-estimation.md)

[Further reading · Daniel Abadi on PACELC](https://www.cs.umd.edu/~abadi/papers/abadi-pacelc.pdf)
