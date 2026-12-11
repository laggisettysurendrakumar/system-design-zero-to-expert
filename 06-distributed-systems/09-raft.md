# Raft

[Previous lesson](08-consensus.md) · [Module index](README.md) · [Next lesson](10-paxos-intuition.md)

## What it means

**Raft** is a consensus protocol for keeping a replicated log in agreement despite some server crashes. It separates leader election, log replication, and safety rules. Its participants use numbered terms and a single leader per term under the protocol.

## Why it matters

A system can keep ordering booking commands if a majority can communicate and recover from some server failures. The rules prevent a new leader from erasing an entry that was already committed.

## Everyday analogy

Picture one coordinator circulating numbered ledger entries. A new coordinator must have a ledger sufficiently up to date to win, rather than being chosen merely because they raised a hand first. The exact voting and commitment rules, not the analogy, are what keep the ledger safe.

## Follow a booking request

1. A candidate requests votes in a term. A voter gives at most one vote per term and checks the candidate's log freshness.
2. The leader appends commands and uses log-matching information to bring followers into agreement.
3. A leader advances commitment using Raft's rules, including its current-term restriction when committing by counting replicas; older entries can become committed indirectly.
4. Committed commands are applied in order. Replies should reflect the actual application result, and clients may still need to resolve timeouts via attempt IDs.

## Worked example

In a five-node Raft cluster, losing two nodes can leave three available for progress under suitable communication. Losing three leaves no majority, so new entries cannot be committed by those two alone. Data may be durably stored on some nodes even when those nodes cannot currently make progress.

## Design tradeoffs and production signals

Use a mature implementation. Tune timeouts based on observed delays, and assess durability, persistent storage and reconfiguration. Linearizable reads require a verified read mechanism beyond reading any follower's local store. Track durable log progress, apply lag, failed elections and commit latency.

## Practice

A follower has appended the latest reservation entry. Can it immediately tell a client that the booking succeeded?

<details>
<summary>Worked answer</summary>

Not solely from appending it. The entry may not be committed or applied, and application can reject a conflicting claim. Read replies also require their own freshness mechanism.

</details>

[Primary reading](https://raft.github.io/raft.pdf)
