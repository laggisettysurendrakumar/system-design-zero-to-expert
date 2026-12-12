# Lab 13: Make a C# message consumer idempotent

A worker can commit work and lose its broker acknowledgement. The next delivery should not repeat the effect. This console app uses real RabbitMQ and PostgreSQL with synthetic loyalty points. First read [Consumer idempotency](../../../07-messaging-and-async/20-consumer-idempotency.md) if the term is new.

## 1. Run it with Docker Compose v2 and Bash

```sh
bash hands-on-labs/csharp/13-idempotent-consumer/check-local.sh
```

The console verifies actual broker redelivery, one durable effect for two overlapping attempts, rollback after an injected exception, and rejection when an existing event ID names a different payload. Both infrastructure services are disposable and have no host-published port.

## 2. Walk through the transaction

1. [Program.cs](Program.cs) receives an event and verifies that its body and broker message agree on the stable event ID.
2. In a PostgreSQL transaction, it attempts to insert the event ID in a table with a unique primary key. A competing insertion cannot get a second claim to the same ID. A duplicate compares the committed payload fields.
3. If the event is new, update the balance and commit the marker with the business effect. The injected failure occurs after the marker but before the effect; transaction disposal rolls it back, and the subsequent retry can apply it.
4. Acknowledge the broker only after the transaction has completed. The test explicitly requeues after commit to recreate the business state left by an ack loss. It demonstrates broker redelivery, not crash recovery of the broker.
5. The final balance is 48: 10 and 20 for the first two events, then 7 and 11 for the recovered events. Delivery duplicates do not count as new awards.

## 3. Know the boundary

The effect and marker share one database. A payment provider or email API does not participate in this transaction; those actions need their own replay identity and reconciliation. This lab models one logical consumer and doesn't define marker retention. Production replay horizons, authorized publishers, payload validation and access policies still need explicit decisions.

**Practice:** How could producers defeat a correct deduplication table? If each retry generates a new identity for the same logical event, it can look like a distinct business operation. Preserve the event identity and scope it to the consuming effect.
