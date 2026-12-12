# Lab 14: Build a transactional outbox in C#

If a booking is saved and the message broker is called separately, a crash between them can silently skip a receipt. An outbox saves the booking and the intent to publish an event in one **local** database transaction. A relay then transfers that intent to the broker. This exercise uses real PostgreSQL and RabbitMQ with synthetic data.

Start with [Transactional Outbox](../../../06-distributed-systems/24-transactional-outbox.md). Use Docker Compose v2 and Bash; database and broker ports stay private to the lab network.

## 1. Run the complete demonstration

```sh
bash hands-on-labs/csharp/14-transactional-outbox/check-local.sh
```

Expect: a failed database transaction leaves no booking/event; a successful one leaves an unsent row; a failure after publisher confirmation leaves that row eligible for retry; two publications carry one stable event ID; the consumer records one synthetic receipt effect. After ACKs, the original channel closes and a new one confirms no unacknowledged message returned to the queue. The script removes its disposable containers and volumes on exit.

## 2. Follow each boundary

1. [Program.cs](Program.cs) opens one PostgreSQL transaction and inserts both the booking row and outbox event. An injected exception causes both changes to roll back. There is no broker call inside the transaction.
2. The relay reads an unsent row, closes its reader, and publishes the stored body with the same message ID. It waits for a RabbitMQ publisher confirmation, then records `sent_at`.
3. The injected relay failure is an exception in the same process just after confirmation; it does not test process restart. On retry, publishing the same event twice is legal because the relay cannot atomically update the broker and database together.
4. The consumer records its synthetic receipt under a unique event ID and acknowledges after the durable result. It verifies both message IDs and the booking value, so two different events cannot make the duplicate test pass accidentally.

## 3. What changes in production?

Use a durable relay process with retry budgets, observability, an explicit approach to poison records, and a retention/cleanup policy. This lab has one sequential relay; multiple relays need atomic claims/fencing or a documented log-based change-capture model. Define ordering by a business key if needed. Measure oldest pending event age instead of counting sent rows alone. Broker confirms and unique effects here are scoped to this disposable path, not a general exactly-once promise. No real receipt is sent.

**Practice:** Why not mark an outbox event sent first, then publish? A crash in the gap would strand an event marked finished even though the broker never received it. Publishing before marking keeps an observable retry path, at the cost of possible duplicates.
