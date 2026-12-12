# Lab 12: Process and acknowledge RabbitMQ jobs in C#

A broker can deliver the same receipt job more than once. This C# console practice app uses real RabbitMQ to distinguish accepting a publish, acknowledging processing, retrying one delivery, and separating a job that cannot be parsed. It never sends real receipts or writes real booking data.

Read the [RabbitMQ lesson](../../../07-messaging-and-async/10-rabbitmq.md). Use Docker Compose v2 and Bash. The containers supply .NET and RabbitMQ; the broker has no host-published port.

## 1. Run it

```sh
bash hands-on-labs/csharp/12-rabbitmq-processing/check-local.sh
```

The console verifies four outcomes: the broker accepts a valid publish; the consumer explicitly requeues it and sees the same message ID with redelivery marked; it acknowledges the subsequent successful handling and checks that it is still gone after closing the delivery channel; a malformed fixture is rejected without requeue and appears in a dead-letter queue (DLQ). A bounded test budget prevents indefinite waiting.

## 2. Trace each boundary

1. [Compose](compose.yaml) starts RabbitMQ on a private network and uses a disposable lab identity. No public broker endpoint is created.
2. [Program.cs](Program.cs) creates a work queue and a dead-letter queue. The work queue configuration routes rejected messages to the dead-letter queue via the default exchange.
3. The publish channel enables confirmations and tracking, marks messages persistent, and uses mandatory routing so an unroutable notification can be surfaced. A confirmed publish is **not** evidence of processing.
4. The worker channel polls with manual acknowledgements to make the demonstration order explicit. It deliberately uses a negative acknowledgement with `requeue: true` once; in production, bounded retry and backoff prevent a hot replay loop.
5. For syntactically invalid JSON, requeueing would not fix the data. The worker sends a negative acknowledgement with `requeue: false` and checks the original message in the DLQ. Delivery tags are meaningful only on the channel that received them.

## 3. Explain the limits

This single-node stack does not prove broker failover or recovery after data loss. The default classic-queue dead-letter path is not lossless under failure; this test shows routing into an available DLQ. The successful receipt processing is synthetic validation, not a durable external effect. A real worker should persist its idempotent effect before acknowledging and have an operational process for dead-letter inspection and safe replay. A long-lived production consumer often uses push delivery and a bounded prefetch; this lab uses polling so the redelivery order is completely reproducible.

**Practice:** Why would an immediate ACK before sending a real receipt be unsafe? A crash after ACK could lose the work. A crash after sending but before ACK can repeat delivery, which calls for an idempotent outcome and reconciliation.

[RabbitMQ acknowledgement and publisher confirm semantics](https://www.rabbitmq.com/docs/confirms)
