# Capstone 2: Recoverable notification delivery

Think of RabbitMQ as a stack of envelopes waiting for someone to deliver them. A worker takes one but doesn't sign it off immediately. First it places a receipt in the recipient's inbox. If the worker disappears before signing, RabbitMQ can hand out the envelope again. The inbox must recognize the repeated envelope so the person doesn't see it twice.

Here, the inbox is an actual Redis record and the envelope is a persistent message in a durable RabbitMQ queue. **This does not send email, text messages or push notifications.** The write to Redis is itself the simulated delivery, not a marker for a separate external side effect.

## 1. Run the whole project

Install Docker, Compose v2, Bash and Python 3. From the repository root:

```bash
bash capstone-projects/csharp/02-notification-system/check-local.sh
```

Expect `PASS stopped-worker backlog, crash/redelivery, one unchanged inbox receipt, conflict isolated`. The script uses a uniquely named Compose project with an internal network and no published ports. On exit it removes only that project's containers and volumes. Build/pull steps require access to normal package/image sources.

## 2. Follow a publication

The same runnable C# project has publisher, worker and inspection modes. The publisher takes a synthetic ID and one of two sample templates. It declares durable queues, publishes a persistent message with the same ID in its metadata and body, and waits for publisher confirms. A confirm means the broker accepted the message; it does not mean a worker delivered it. If a confirmation is ambiguous to a caller, retrying with the same ID and payload is safer than creating a new logical notification.

## 3. Make redelivery harmless

The worker takes messages without automatic acknowledgement. `StringSetAsync(..., When.NotExists)` maps to a conditional write: only the first worker can put a receipt at a given ID. On a repeat, it compares the normalized payload against the saved receipt, keeps the original delivery ID, and only then acknowledges. Reusing the ID with different content is rejected and dead-lettered instead of silently changing the first receipt.

This ordering matters: acknowledging before the Redis write can lose a notification, whereas writing first can produce a duplicate attempt. The design handles the latter by representing the inbox effect as a single atomic Redis write. It doesn't claim exactly-once broker delivery or exactly-once side effects at a third-party provider.

## 4. Run the outage drill

The harness begins with both dependencies healthy and no worker. It publishes four envelopes, confirms the backlog, and inspects an empty inbox. One worker then writes the first receipt and intentionally exits with code 73 before acknowledgement. A fresh worker sees a broker-marked redelivery and drains pending deliveries. The test compares the first receipt before and after restart, verifies a second receipt, and peeks at the dead-letter queue to verify the exact conflicting payload and broker rejection reason. The test stops a worker, not the broker or Redis.

## 5. Try the learner commands

In this folder, on a fresh named project:

```bash
docker compose -p learn-notice build toolbox
docker compose -p learn-notice up -d --wait rabbit redis
docker compose -p learn-notice run --rm toolbox publish practice-1 welcome
docker compose -p learn-notice run --rm toolbox inspect practice-1
docker compose -p learn-notice run --rm toolbox worker-drain 1
docker compose -p learn-notice run --rm toolbox inspect practice-1
docker compose -p learn-notice down -v
```

Expect `QUEUED practice-1`, `PENDING`, `DELIVERED practice-1`, then a JSON receipt with a delivery ID. The final command deletes this named lab's data. For a long-running worker, use `docker compose -p learn-notice up -d toolbox` instead of the drain command, and stop it with Compose. A second worker can process independent notifications with `--scale toolbox=2`; the lab CI does not measure throughput or cross-worker races.

## What is still missing for real notifications?

The lab uses local credentials, a single broker, single Redis instance, a simple bounded CLI drain, and polling for classroom clarity. Production would use consumer prefetch and backpressure, authentication/TLS, higher availability, storage/retention policy, monitoring and controlled retries. The local classic DLX republish is not lossless across broker failures; the test only verifies dead-letter routing with a healthy single broker. Redis is configured for AOF and no eviction, but no test here proves Redis durability after host/disk loss. If a provider sends email and supports an idempotency key, propagate the stable ID and reconcile uncertain calls. If it does not, a Redis receipt alone cannot rule out a duplicate provider send.

**Practice:** Why is the inbox key not deleted after ACK? Because an earlier publisher retry can deliver the same logical notification again even after the first envelope is acknowledged. Keep a receipt for at least the retry/replay horizon that the system promises.

See [RabbitMQ confirmations and acknowledgements](https://www.rabbitmq.com/docs/confirms) and [Redis SET](https://redis.io/docs/latest/commands/set/).
