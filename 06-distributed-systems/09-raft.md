# Raft

[Previous lesson](08-consensus.md) · [Module index](README.md) · [Next lesson](10-paxos-intuition.md)

**Before you start.** Read a pair of numbers in priority order.

**Learning objective.** Evaluate Raft voting freshness and identify why a long log may lose.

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

## Decision walkthrough — Consider vote

A cinema follower ends at term 6, index 90. Candidate A ends at term 5, index 100. Those ten extra positions do not compensate for the older last term. Candidate B ends at term 6, index 92 and passes the freshness test. This comparison uses the term of the last log entry, distinct from the term of the election. A voter must also check election term and its recorded vote. Persist voting state before replying so a restart cannot grant a second vote.

```mermaid
flowchart TD
  A["Consider vote"] --> B{"New election and eligible fresh log?"}
  B -->|Yes| C["Persist vote before granting"]
  B -->|No| D["Inspect prior vote"]
  D --> E{"Same valid request already granted?"}
  E -->|Yes| C
  E -->|No| F["Decline vote"]
```

**A second domain.** A replicated job scheduler must preserve confirmed assignments when leadership changes. A new leader reconciles conflicting uncommitted suffixes before relying on followers for new commitments. Keep external job IDs stable across retries.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
local = (6,90)
candidates = [(5,100),(6,89),(6,92),(7,80)]
print([last >= local for last in candidates])
```

Expected output

```text
[False, False, True, True]
```

Python compares tuple fields from left to right. These are freshness results only. Lab 10 shows a standby log catching up. It does not run a Raft election.

## Design tradeoffs and production signals

Use a mature implementation. Tune timeouts based on observed delays, and assess durability, persistent storage and reconfiguration. Linearizable reads require a verified read mechanism beyond reading any follower's local store. Track durable log progress, apply lag, failed elections and commit latency.

## Practice

A follower has appended the latest reservation entry. Can it immediately tell a client that the booking succeeded?

<details>
<summary>Worked answer</summary>

Not solely from appending it. The entry may not be committed or applied, and application can reject a conflicting claim. Read replies also require their own freshness mechanism.

</details>

## Interview scenario

Can a leader directly commit an older-term entry just because it now appears on three of five nodes?

<details>
<summary>Worked answer</summary>

Raft’s leader advances commitment by counting replicas for an entry in its current term. Once that entry commits, the preceding log prefix commits with it. Counting an older entry alone can be unsafe.

</details>

## What to remember

Compare last entry term before index and distinguish election eligibility from commitment.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://raft.github.io/raft.pdf)
