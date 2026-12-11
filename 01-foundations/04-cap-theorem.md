# CAP theorem

[Previous reading](../01-foundations/03-latency-and-throughput.md) · [Module](README.md)

**Design question** · What may two disconnected booking regions promise about one remaining seat?

CAP concerns consistency, availability and partition tolerance. Here consistency means operations appear to occur in a single order respecting real time. Availability in the theorem requires eventual responses from non-failing nodes for operations covered by the service specification. It differs from a monthly uptime percentage.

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

[Further reading · Daniel Abadi on PACELC](https://www.cs.umd.edu/~abadi/papers/abadi-pacelc.pdf)
