# Lab 18: Rebuild booking state from PostgreSQL events in C#

In **event sourcing**, the authoritative history is the sequence of accepted business changes, not a mutable row containing the current booking. This console app stores events in real PostgreSQL, rebuilds state and compares full replay with snapshot plus tail.

Read the [Event Sourcing lesson](../../../08-architecture-patterns/11-event-sourcing.md). Use Docker Compose v2 and Bash; the database is disposable and private.

## 1. Run

```sh
bash hands-on-labs/csharp/18-event-sourcing/check-local.sh
```

The checks verify that a hold, confirmation, and cancellation produce only three events; a stale version and invalid transition do not append; only one of two confirmation attempts wins; and replay actually loads snapshot 2, applies one tail event, and matches full replay.

## 2. Follow the implementation

1. [Program.cs](Program.cs) begins from an available booking and defines deterministic state transitions: hold, confirm, then cancel. Replaying events does not call other services.
2. `BookingStore.Append` derives current state, checks the expected version and validates the transition. A conditional stream-version update and event insert share a transaction, so a competitor cannot commit the same next version. The stream row is coordination metadata, not authoritative stage state.
3. Full replay applies accepted events by version. A gap or an impossible transition is an error, not something to skip.
4. The lab takes a snapshot after confirmation and appends a cancellation. The second replay loads that known snapshot and applies the later event. The snapshot is a performance aid. The source of truth remains the append-only history.
5. The console checks final state and event count rather than assuming every successful database call corresponds to a new event.

## 3. Do not use this as an unbounded production event store

This fixture uses one booking stream, a small event vocabulary, and a trusted internal snapshot function. It does not build an external event transport, enforce database permissions for immutable production storage, process schema upgrades, or solve privacy-driven retention. A real store verifies snapshots and protects the append path; a real replay should not re-send payments or emails. Expected-version conflicts require rereading before applying a valid command, not rerunning an old action blindly.

**Practice:** If the snapshot row is absent, what happens? Replay can begin at version 0 and rebuild the state. If the event log is incomplete, a snapshot alone does not prove the missing history was valid.
