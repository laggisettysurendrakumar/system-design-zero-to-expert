# Consensus

[Previous lesson](07-leader-election.md) · [Module index](README.md) · [Next lesson](09-raft.md)

**Before you start.** Know how replicas store ordered commands.

**Learning objective.** Separate an agreed decision from its execution and client acknowledgment.

## What it means

**Consensus** is a protocol that lets a group choose one value or ordered entry despite some failures. Common requirements include **agreement** (decisions do not conflict), validity (a decision is an allowed proposal), and progress under the stated assumptions. Those assumptions are part of the promise.

## Why it matters

Machines can hear different messages and see different failures. A booking authority cannot let each participant independently decide who booked A12. Consensus can provide a shared sequence of decisions, but it does not automatically implement the booking rule itself.

## Everyday analogy

A committee must publish one result. Individual members can hear different motions, yet once a result is final they cannot ratify a conflicting one. Unlike a physical meeting, a participant may receive earlier messages late or disappear mid-vote.

## Follow a booking request

1. A leader proposes adding a reservation command to the replicated log, an ordered record of operations.
2. Participants record and respond under the protocol. The leader treats the entry as committed only when that protocol permits it.
3. Nodes apply committed entries consistently. A deterministic state machine must still enforce the seat's business rule.
4. If progress cannot be made, the service should stop acknowledging new confirmed decisions and report the limitation.

## Worked example

On five nodes, a 3–2 partition can let an eligible majority progress. The two-node side should not independently commit. If a client times out on the majority side, the command might later appear as committed; durable request identity is needed even with a consensus log.

## Decision walkthrough — Receive proposal

The cinema proposes a hold at log position 42. A follower may store a proposal before it is decided. Only after the protocol commits it should workers apply it to the seat map. If the buyer loses the response, a retry can enter another log position. Record the operation ID in the state machine so both positions produce one hold. For five voters, a majority needs three. If only two can communicate, delay new decisions and preserve previously committed state.

```mermaid
flowchart TD
  A["Receive proposal"] --> B{"Decision committed?"}
  B -->|Yes| C["Apply once by request ID"]
  B -->|No| D["Recover log status"]
  D --> E{"Commit verified?"}
  E -->|Yes| C
  E -->|No| F["Keep decision pending"]
```

**A second domain.** A school assigns the final scholarship. Agreeing on an ordered list of applications helps only if every worker uses the same tie rule. Include the tie-breaking input in the command instead of reading local time during replay.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
log = [(42,"X"),(43,"X"),(44,"Y")]
applied = {}
for slot,request in log:
    applied.setdefault(request,slot)
print(applied)
```

Expected output

```text
{'X': 42, 'Y': 44}
```

The input represents already committed entries. The dictionary tracks the first result per request. Lab 13 tests the duplicate-effect problem outside a consensus implementation. Persist the marker with the state change.

## Design tradeoffs and production signals

Use consensus for essential shared ordering or membership, not for every low-value event. Know the fault model: common protocols handle crashes under stated conditions, not arbitrary malicious behavior. Measure commit latency, leader changes, replication backlog, and periods without quorum.

## Practice

If a system uses consensus to order seat commands, can two commands for A12 both get appended?

<details>
<summary>Worked answer</summary>

Yes. The log can contain two attempts. The state machine must apply the invariant so at most one successful claim results. Agreement on command order is not the same as authorization of every command.

</details>

## Interview scenario

Why can two replicas with the same log still disagree on hold expiry?

<details>
<summary>Worked answer</summary>

Computing expiry from each machine’s current clock can yield different outcomes. Replicate the chosen expiry or an explicit expiration command and use deterministic application rules.

</details>

## What to remember

Agree on the command, apply it deterministically and remember results across retries.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://lamport.azurewebsites.net/pubs/paxos-simple.pdf)
