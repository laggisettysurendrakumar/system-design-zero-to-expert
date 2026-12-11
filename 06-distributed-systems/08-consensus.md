# Consensus

[Previous lesson](07-leader-election.md) · [Module index](README.md) · [Next lesson](09-raft.md)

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

## Design tradeoffs and production signals

Use consensus for essential shared ordering or membership, not for every low-value event. Know the fault model: common protocols handle crashes under stated conditions, not arbitrary malicious behavior. Measure commit latency, leader changes, replication backlog, and periods without quorum.

## Practice

If a system uses consensus to order seat commands, can two commands for A12 both get appended?

<details>
<summary>Worked answer</summary>

Yes. The log can contain two attempts. The state machine must apply the invariant so at most one successful claim results. Agreement on command order is not the same as authorization of every command.

</details>

[Primary reading](https://lamport.azurewebsites.net/pubs/paxos-simple.pdf)
