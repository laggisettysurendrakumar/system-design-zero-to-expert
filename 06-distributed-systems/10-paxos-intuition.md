# Paxos intuition

[Previous lesson](09-raft.md) · [Module index](README.md) · [Next lesson](11-distributed-transactions.md)

**Before you start.** Recall that majorities overlap.

**Learning objective.** Choose the value a Paxos proposer must carry forward after a prepare round.

## What it means

**Paxos** is a family of consensus protocols. Basic Paxos chooses one value using numbered proposals and groups of participants called **acceptors**. Multi-Paxos uses related ideas to agree on many values, commonly entries in a replicated log.

## Why it matters

If a proposer loses contact after getting some acceptances, the next proposer cannot safely start from a blank slate. Higher proposal numbers and overlapping quorums help the next attempt preserve a value that may already have been chosen.

## Everyday analogy

A committee uses numbered ballots. A new chair asks members what they have already accepted and must respect the relevant history rather than declaring a new winner. A majority vote alone is not the whole process.

## Follow a booking request

1. A proposer sends a preparation request with a fresh ballot number and obtains promises from a quorum.
2. If respondents report accepted proposals, the proposer follows the rule to use the value of the highest-numbered accepted proposal it heard; otherwise it can propose its own value.
3. It asks a quorum to accept that ballot and value. Acceptors honor their promises about higher ballots.
4. A value becomes chosen after the required acceptances; another participant may learn this later. A replicated booking engine applies its chosen entries to enforce the seat rule.

## Worked example

With acceptors A, B, C, suppose A and B accepted X at ballot 7. A new proposer prepares ballot 8 with B and C. B's response carries X, so the new proposer cannot freely substitute Y just because it did not talk to A. The majority overlap is useful because of the rule that preserves prior accepted values.

## Decision walkthrough — Prepare one slot

A cinema uses one decision slot for a screening assignment. Acceptor B reports ballot 7 with X. C reports ballot 4 with Y. After obtaining valid promises for ballot 8 from both, the proposer must carry X because 7 is the highest accepted ballot in those replies. The proposer does not need to know whether X already won. If neither reported an accepted value, it could propose its own choice. If a higher ballot intervenes, gather a fresh quorum of promises before trying again.

```mermaid
flowchart TD
  A["Prepare one slot"] --> B{"Promise quorum received?"}
  B -->|Yes| C["Inspect highest accepted ballot"]
  B -->|No| D["Retry with higher ballot"]
  D --> E{"New promise quorum?"}
  E -->|Yes| C
  E -->|No| F["Wait without choosing"]
```

**A second domain.** A competition awards one prize. A replacement coordinator cannot discard prior acceptance records simply because no winner announcement arrived. Durable records protect the choice across coordinator crashes.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def choose(replies, own):
    prior = [r for r in replies if r is not None]
    return max(prior)[1] if prior else own
print(choose([(7,"X"),(4,"Y")],"Z"),choose([None,None],"Z"))
```

Expected output

```text
X Z
```

Both inputs assume a valid promise quorum and unique ballot numbers. The function selects a proposal. A further acceptance quorum is needed to choose it. Compare the evidence in Lab 10 with the promises and accepted values required here.

## Design tradeoffs and production signals

Prefer studied implementations over inventing a protocol. Under contention, repeated higher ballots may prevent progress until the system can sustain a stable proposer or other progress conditions. Monitor retries, ballot churn and commit delay. Distinguish chosen, learned and applied; these can be different moments.

## Practice

Why should a proposer not choose a new value simply because its previous attempt timed out?

<details>
<summary>Worked answer</summary>

Enough acceptors could already have chosen the old value while replies were lost. A new ballot must recover the relevant acceptance history through the prepare phase.

</details>

## Interview scenario

Does a lone acceptance prove X was chosen?

<details>
<summary>Worked answer</summary>

No. It may be part of a majority the observer has not heard from. The prepare rule preserves safety despite incomplete knowledge. A new proposer cannot simply erase that evidence.

</details>

## What to remember

Promises constrain future ballots. Accepted values constrain what later proposers can safely propose.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://lamport.azurewebsites.net/pubs/paxos-simple.pdf)
