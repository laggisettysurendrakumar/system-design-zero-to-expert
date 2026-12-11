# Paxos intuition

[Previous lesson](09-raft.md) · [Module index](README.md) · [Next lesson](11-distributed-transactions.md)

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

## Design tradeoffs and production signals

Prefer studied implementations over inventing a protocol. Under contention, repeated higher ballots may prevent progress until the system can sustain a stable proposer or other progress conditions. Monitor retries, ballot churn and commit delay. Distinguish chosen, learned and applied; these can be different moments.

## Practice

Why should a proposer not choose a new value simply because its previous attempt timed out?

<details>
<summary>Worked answer</summary>

Enough acceptors could already have chosen the old value while replies were lost. A new ballot must recover the relevant acceptance history through the prepare phase.

</details>

[Primary reading](https://lamport.azurewebsites.net/pubs/paxos-simple.pdf)
