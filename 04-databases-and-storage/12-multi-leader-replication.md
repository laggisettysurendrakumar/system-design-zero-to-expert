# Multi-Leader Replication

[Previous lesson](11-leader-follower-replication.md) · [Module index](README.md) · [Next lesson](13-sharding.md)

**Before you start.** Understand how a single writer orders competing changes.

**Learning objective.** Separate changes that can merge safely from promises that require coordination.

## What it means

**Multi-leader replication** allows more than one leader to accept writes for the same logical dataset. The leaders exchange changes. A **conflict** occurs when independent writes cannot both be applied with the intended meaning.

## Why it matters

Multiple writing locations can reduce latency and some dependency on a remote region. They can also create inconsistent customer promises during a network split. Decide which operations are safe to accept independently before turning on local writes.

## Everyday analogy

Two ticket offices can each update a mailing list and exchange edits later. That is more forgiving than both promising the same last seat independently. Unlike paper ledgers, a database can detect or order some conflicts, but it cannot make two incompatible promises both true.

## Follow a booking request

1. Let multiple offices update event descriptions that can tolerate delayed merging.
2. For a shared seat, choose a single write authority per event or use a mechanism that actually coordinates ownership before confirming.
3. Replicate changes with stable event and attempt identifiers. If two versions conflict, apply an explicit product rule or record the conflict for resolution rather than silently losing history.
4. Surface replication delay and repair progress after an outage.

## Worked example

Region A accepts a hold for A12 at 10:00:00 and region B accepts another hold at 10:00:01 while disconnected. “Last write wins” can converge the stored state to one winner, but both customers already saw success. Clock differences can also make wall-clock order unreliable. Preserve the invariant by coordinating claims, assigning disjoint inventory, or refusing to confirm when the authority is unavailable.

## Which edits can the cinema accept offline?

Two offices edit the same movie listing. A adds a Telugu subtitle tag while B adds an accessibility tag. If tags can only be added during this workflow, combining both sets keeps every addition. Repeating a delivery leaves the result unchanged. If editors can remove a tag, a plain union can bring it back. Record removal intent or route disputed changes to an editor.

Now consider A12. A merge that selects one customer still leaves two confirmation emails. Give A ownership of seats 1 through 60 and B ownership of 61 through 100. During a network break A can satisfy at most 60 of 75 distinct requests for any available seat. If B receives ten requests, 30 seats there remain unused. That unused capacity is the price of avoiding overlapping sales during the break.

After reconnection, compare claim IDs and identify any double confirmations before resuming disputed sales. Preserve both records for support. Transfer inventory only after the old owner stops accepting claims for the transferred seats.

**Collaborative recipes.** Two cooks can independently add serving suggestions. Combining two independently chosen oven temperatures into one number would invent a recipe neither tested. Keep both revisions and require a reviewer to choose.

```mermaid
flowchart TD
A[Local change] --> B{Additive metadata?}
B -->|Yes| C[Save local addition]
C --> D[Merge sets on reconnect]
B -->|No| E{Exclusive seat claim?}
E -->|No| F[Preserve conflicting revisions]
E -->|Yes| G{Own this seat?}
G -->|Yes| H[Claim conditionally]
G -->|No| I[Route to owner or defer]
```

## Experiment — Count promises after a merge

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
tags_a = {"Telugu"}
tags_b = {"Accessible"}
print(sorted(tags_a | tags_b | tags_a))
confirmed = [("A12", "Mira"), ("A12", "Dev")]
merged = dict(confirmed)
print(len(confirmed), len(merged), merged["A12"])
print(dict(reversed(confirmed))["A12"])
```

Expected output

```text
['Accessible', 'Telugu']
2 1 Dev
Mira
```

The dictionary retains the last delivered value. Reversing delivery changes the winner. A deterministic ordering rule could make both copies agree, yet the two original promises would still exist. Count customer confirmations separately from database rows when investigating an incident.

**[C# lab](../hands-on-labs/csharp/10-postgres-replication/README.md)** — Identify which node accepts the marker write. Sketch what additional conflict information would be necessary if both nodes could edit the same record independently.

## Design tradeoffs and production signals

Good candidates include append-only events with unique IDs or updates with well-defined merge semantics. Poor candidates include shared scarce inventory without coordination. Test conflicts, clock differences, and the maximum time systems diverge. Track replication backlog, conflict frequency and reconciliation outcomes.

## Practice

If each venue owns its own disjoint block of seats, can different venues sell concurrently?

<details>
<summary>Worked answer</summary>

Yes, if only the owner can sell seats in its block and ownership transfers themselves cannot overlap. That is partitioned write authority rather than independent promises for the very same seat.

</details>

## Interview scenarios

1. If B lends ten seats to A, how many of A’s 75 requests can succeed?
2. Would synchronized clocks make last-write-wins safe for A12?

<details>
<summary>Worked answers</summary>

1. After a verified transfer A owns 70 seats and can serve 70. A cannot assume the transfer happened while B might still sell those seats.
2. Accurate clocks can help order updates. They cannot retract a confirmation. Require a single authority or coordinated decision before promising the seat.

</details>

## Key takeaways

Define the merge rule for each operation. A converged database can still contain evidence of a broken customer promise.

## References

[Primary reading](https://www.postgresql.org/docs/current/logical-replication-conflicts.html)
