# Lab 11: Publish and consume booking events with Kafka and C#

A producer appends a record to Kafka. A consumer can read the same record again if its group has not committed progress. This C# console app uses a real Kafka broker in KRaft mode on a disposable Compose network. No Kafka port is published to the host. Read the [Kafka lesson](../../../07-messaging-and-async/07-apache-kafka.md) first if useful.

## 1. Run with Docker Compose v2

From the repository root, using Bash and a Compose version that supports `up --wait` and `run --build`:

```sh
bash hands-on-labs/csharp/11-kafka-producer-consumer/check-local.sh
```

Expect two events in partition 0. The first consumer gets BookingConfirmed without committing its offset. A new consumer in the same group gets it again and commits. The group then resumes at ReceiptRequested. A different group still gets BookingConfirmed. The test exits nonzero if these identities, offsets or ordering differ. The script removes its Compose project and volumes when it finishes.

To inspect Kafka manually, from the lab directory run `docker compose up -d --wait kafka`, then `docker compose run --rm --build demo`. The console creates a fresh topic and group names each time. Clean up with `docker compose down -v`.

## 2. Follow the producer and consumer

1. [Compose](compose.yaml) starts a single combined Kafka controller/broker, with an advertised address accessible to app containers and replication factor one for group offsets. This is not a highly available broker.
2. [Program.cs](Program.cs) explicitly makes a one-partition topic. The producer sends two synthetic records with the same booking key and waits for their broker results.
3. Each consumer joins a named **group**, reads and validates a record, then optionally commits its next position. Auto commit and auto offset storage are disabled so the example is explicit. The cancellation budget bounds the read; the synchronous checkpoint and close do not share that read deadline.
4. Closing without commit demonstrates repeat delivery to the same group. It is not a test that a forced process crash recovered, nor proof an external side effect ran exactly once.
5. The independent group starts from the beginning because it has no saved offset and the topic retains both records. Reading does not delete a record like removing a task from a mailbox.

## 3. Decide what a real service would need

A consumer must persist the business effect safely before committing progress; when the effect and Kafka offset are in different systems, a failure can still redeliver. Make the effect idempotent. An idempotent producer helps with producer retries within its protocol scope, but it does not protect an email or payment provider. Test multi-partition routing, broker replication, retention, schema compatibility and rebalances separately before relying on this pattern in production. PLAINTEXT and no authentication are intentional only inside this private local lab network.

**Practice:** What happens if a receipt is saved before a worker loses its commit acknowledgement? The next worker may see the event again. Use an authoritative receipt key to resolve the already performed effect instead of repeating it.

[Apache Kafka Docker quickstart](https://kafka.apache.org/41/getting-started/quickstart/)
