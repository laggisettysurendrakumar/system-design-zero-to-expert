# Capstone 3: Event-driven commerce

Buying a train seat is not one database call when Orders, Inventory and Payments own different data. Think of it as a chain of receipts. One service commits its own step and leaves the next message for a worker to send. If payment is rejected, inventory needs a new transaction to return the seats. Nobody rolls back another service's database.

## 1. Run and verify

Install Docker with Compose v2, Bash and Python 3. From the repository root:

```bash
bash capstone-projects/csharp/03-event-driven-commerce/check-local.sh
```

The script starts disposable dependencies and three independently running ASP.NET Core service processes from one .NET image. It uses loopback-only host ports, a unique Compose project and image tag, and test data. No payment provider, email, external website or real account is contacted. Expect one PASS for rejected and approved order states, then one for actual delivery replay and the trace.

## 2. Walk through the chain

1. **Orders:** the API records `RESERVING` and a Reserve outbox message in one PostgreSQL transaction. The request returns 202, which means accepted, not paid. Retrying the same order ID and input does not create a second order; reusing it with a different quantity or outcome is rejected.
2. **Inventory:** reserves stock with a guarded update and writes an event. If stock is insufficient, Orders moves to `OUT_OF_STOCK`. A successful reserve leads to a Pay event.
3. **Payments:** writes one synthetic decision per order and emits Declined or Authorized. The request's boolean only controls the classroom fixture, not a real payment decision.
4. **Orders and Inventory:** a Declined decision moves the order to `RELEASING` and sends Release. In one transaction Inventory moves the hold from HELD to RELEASED, increments stock, and writes Released. Only that event lets Orders return `CANCELLED`. The approval branch commits the hold and reports `CONFIRMED`.

## 3. Work through the failure window

Each service uses an inbox primary key to deduplicate events. Within its transaction it writes the inbox marker, the durable step, and its outbound messages. The relay reads the outbox, waits for RabbitMQ publisher acknowledgement, then marks the row sent. A process loss after confirmation but before marking can therefore cause a duplicate publication; consuming idempotently matters.

The drill stops Inventory after it commits the Release transaction but before acknowledging the message. A fresh process reads the same durable outbox and the real broker redelivery. It cannot increment stock twice because an event ID is unique and only a HELD reservation can be released. The verifier checks that rejection restores availability to 10 rather than 12, and a later approval reduces it to 9. This is not a distributed atomic rollback.

## 4. Read a cache and a trace

Inventory's catalog route caches product metadata in real Redis for one minute and the check observes a miss then a hit. It does not cache stock or payment state; those decisions use PostgreSQL. An unavailable cache falls back to immutable metadata from the database; a cache failure is not injected in this drill.

The .NET OpenTelemetry SDK captures incoming ASP.NET spans and emits selected message-processing spans to stdout. The application copies a W3C trace context into each durable event so downstream consumers can become descendants after a broker hop. The drill verifies a shared exported trace ID and non-empty parents on the decline, release and completion path; it does not reconstruct every span edge or deploy a tracing backend.

## 5. Run it by hand

From this folder, use an isolated project. Leave default loopback ports 5080 and 5081 free:

```bash
docker compose -p learn-shop build orders
docker compose -p learn-shop up -d --no-build
curl --noproxy '*' -i -H 'Content-Type: application/json' \
  -d '{"quantity":2,"decline":true}' http://127.0.0.1:5080/orders/practice
curl --noproxy '*' http://127.0.0.1:5080/orders/practice
curl --noproxy '*' http://127.0.0.1:5081/lab/stock
docker compose -p learn-shop logs --no-color inventory orders payments
docker compose -p learn-shop down -v
```

Poll the status until it reaches CANCELLED, then read the stock or logs. The final command deletes only this named lab's data. The crash is enabled only by the test harness.

## Limits and review questions

A single PostgreSQL server hosts three databases with distinct accounts, schemas and transactions. A shared server is still a shared failure domain, and RabbitMQ and Redis are single nodes. This capstone uses one outbox relay per role, no distributed lease, no external payment/reconciliation, no poison-queue recovery or automatic dependency reconnection, no production security, and no durability result for host loss. The malformed-internal-message path fails fast rather than pretending to recover. Real workers need bounded retries, isolated rejects, instrumentation and a way to reconcile stuck orders.

**Practice:** Suppose the Redis cache is correct but outdated. Could it cause overbooking here? No. Cached product names are display data. Reservation and compensation validate and update real inventory inside its own transaction.
