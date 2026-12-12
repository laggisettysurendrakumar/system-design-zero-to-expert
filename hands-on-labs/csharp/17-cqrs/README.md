# Lab 17: Separate booking commands from read queries in C#

CQRS uses different models for changing state and reading it. In this example the command model enforces one seat hold; the query model is a display snapshot that can be temporarily older. Separate **models** do not require separate databases or microservices. The console uses one real PostgreSQL database with distinct tables and a deliberately paused projection.

Read the [CQRS lesson](../../../08-architecture-patterns/10-cqrs.md). Use Docker Compose v2 and Bash. The fixture is synthetic and uses no host-published database port.

## 1. Run the lab

```sh
bash hands-on-labs/csharp/17-cqrs/check-local.sh
```

The console verifies that the seat command reaches version 1 while the query still shows 0; both stale and already-held commands fail; the projection catches up once; and duplicate or older versions cannot replace it. An injected failure after another seat update leaves no change event and still allows a retry at the original write version.

## 2. Follow the implementation

1. [Program.cs](Program.cs) creates a write table, a durable change table, and a separate display table.
2. `BookingCommands.Hold` changes the authoritative row only if it is available at the expected version. It writes a change in the same transaction and returns the committed version.
3. `SeatQueries.Get` reads only the projection. It can still show the old representation until the projector runs; use the returned command outcome for confirmation.
4. The sample explicitly runs `Projection` after verifying the lag. Its version-guarded upsert ignores stale and repeated snapshots. Its records carry the full displayed state, not partial patches that need contiguous replay.

## 3. Decide if separation is justified

A real projector would need checkpoints, replay policies and operational monitoring. This console intentionally reads all fixture changes and runs one projector on demand, so the lag is deterministic. It does not implement a real-time event bus or prove that every production projection is fresh. The writer stores current state; this lab is **not** event sourcing. If command and read needs are both simple, one model may be easier to operate.

**Practice:** A confirmed seat still appears free in the map. Would refreshing the page always fix it? No. A read from the same lagged projection can still be stale. Show the committed command outcome or require a read at least as recent as that version.
