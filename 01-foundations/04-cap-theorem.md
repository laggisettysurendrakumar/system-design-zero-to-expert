# CAP theorem

[Previous reading](../01-foundations/03-latency-and-throughput.md) · [Module](README.md)

**Learning goal** · Recognize a network partition, explain its consequences for reads and choose which promises to keep during an outage.

## What it means

The **CAP theorem** describes a limit on systems that keep copies of data on different machines. A copy is a *replica*. The three letters describe precise promises or conditions.

- **Consistency (C)** means operations behave as if there were one up-to-date copy. Once a write has completed, a later read must reflect it or a subsequent write.
- **Availability (A)** means every request received by a functioning node eventually gets a result permitted by the operation. Simply reporting that the service is unavailable does not fulfill that promise.
- **Partition tolerance (P)** concerns a network failure that prevents groups of machines from exchanging messages even though the machines themselves can still run.

If the groups can stay disconnected indefinitely, a system cannot guarantee both C and A for every operation. A replica may need information it cannot obtain to answer correctly.

## Why it matters

When a link breaks, the product still needs a rule for what users can do. For each operation, decide whether an older answer is acceptable or whether the service must wait or decline the request. Making that decision in advance keeps an outage from turning into a broken promise to a customer.

## Apply the concept

**What may two disconnected booking regions promise about one remaining seat?**

Two branches share a paper register over a phone line. When the line drops, each can still see yesterday’s balance. In software a delayed message may look identical to a failed link.

### Construct a contradiction

1. Both replicas start with seat A free. Communication stops.
2. East completes a reservation. After confirmation the buyer reads from West.
3. West has received no update. If it always answers from local state it may return free. That breaks the single-copy illusion.
4. West can wait for coordination or decline the operation. With an indefinitely broken link it cannot guarantee a successful read.

Use an authoritative writer for confirmation. Let the browsing screen show an explicitly provisional view. A majority protocol can keep a majority side serving while the minority loses write availability. The theorem does not prescribe what happens to every endpoint during healthy operation.

```mermaid
sequenceDiagram
    participant E as East replica
    participant B as Buyer
    participant W as West replica
    B->>E: Reserve seat A
    E-->>B: Confirmed
    Note over E,W: Link is down before the update reaches West
    B->>W: Read seat A
    alt Read local copy
        W-->>B: Free
    else Require current ownership
        W-->>B: Unable to confirm current state
    end
```

## An offline shared shopping list

A **replica** is another copy of the same logical data. A **partition** means copies cannot exchange the messages they need. Suppose two phones show a shared list containing only rice. Phone A adds milk and receives confirmation. Phone B then opens the list while the phones still cannot communicate.

From B’s perspective two histories are possible. In one, A added milk. In the other, nobody edited the list. B’s local evidence is identical in both histories. If B must always return the latest confirmed contents, it cannot know which answer to return. An offline-first list can instead promise to show B’s last synchronized version, label pending changes and merge additions later. A booking confirmation makes a stronger promise because two customers cannot use the same seat.

**Make a prediction.** Would synchronizing the phone clocks make B’s answer knowable during the partition?

<details>
<summary>Compare your reasoning</summary>

No. A clock can date information that arrived. It cannot tell B that milk was added. The missing evidence is the update itself. Ask what an offline read actually promises before applying a CAP label to the whole app.

</details>

## Work through a three-replica failure

The cinema keeps three copies of its booking record. East can reach Central. West can only reach local users. Assume an established leader in East and a protocol requiring two replicas to commit a write. West saw A1 free before the split.

| Time | East and Central | West |
| --- | --- | --- |
| 10:00 | All copies agree that A1 is free | A1 free |
| 10:01 | Link to West fails | Local service still runs |
| 10:02 | Both acknowledge Mira’s booking | No message arrives |
| 10:03 | Mira opens another screen | Her request reaches West |

A leader that still has the authority to commit can complete the sale on the majority side. West cannot prove that its local view is current. For a seat preview it can label that view as potentially stale. For a guaranteed ownership check it must obtain authoritative evidence or withhold the result.

**Why two votes?** Every pair chosen from three members shares at least one member with every other pair. This overlap is useful to a consensus protocol. It needs rules for elections, ordering and recovery too. Simply asking two servers for an answer does not establish a safe leader.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
from itertools import combinations

pairs = list(combinations(["East", "Central", "West"], 2))
assert all(set(a) & set(b) for a in pairs for b in pairs)
reachable = {"East", "Central"}
print([pair for pair in pairs if set(pair) <= reachable])
```

<details>
<summary>Expected result and experiment</summary>

```text
[('East', 'Central')]
```

Change reachable to just West. No pair remains. The program tests membership and overlap only. It models neither message ordering nor the validity of an elected leader.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/10-postgres-replication/README.md).** Compare a primary with its follower. Explain which observations show lag and what additional evidence would be needed to claim a network partition.

## Check your reasoning

A designer proposes merging reservations by latest timestamp when the link heals. Which promise is at risk?

<details>
<summary>Worked solution</summary>

A merge may converge to one row after two buyers received confirmations. Clock accuracy cannot undo either promise. Allocate disjoint seat ownership in advance or coordinate before confirming.

</details>

## Interview follow-up

Can preallocating 50 tickets to each region avoid coordination?

<details>
<summary>Compare your answer</summary>

For interchangeable tickets the sum can stay within 100 if allocations are durable and never double-spent. A region may exhaust its share while the other has spare tickets. Named seats need distinct ownership.

</details>

## Design review

**Does a five-second timeout satisfy CAP availability?**

<details>
<summary>Worked answer</summary>

A timeout bounds the user’s wait, but the requested operation still lacks a valid result. CAP availability concerns eventual completion even during an indefinite partition.

</details>

**What should happen when West reconnects?**

<details>
<summary>Worked answer</summary>

Catch up from committed history and verify the applied position before routing freshness-sensitive traffic back. Never reissue a previously uncertain purchase without first resolving its operation ID.

</details>

[Continue to PACELC and architectural trade-offs](05-pacelc-and-architectural-trade-offs.md)

[Further reading · Daniel Abadi on PACELC](https://www.cs.umd.edu/~abadi/papers/abadi-pacelc.pdf)
