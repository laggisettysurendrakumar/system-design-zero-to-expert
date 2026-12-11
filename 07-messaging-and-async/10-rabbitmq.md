# RabbitMQ

[Previous lesson](09-event-streams.md) · [Module index](README.md) · [Next lesson](11-azure-service-bus.md)

## What it means

**RabbitMQ** is a message broker that can route published messages through **exchanges** to queues. A **binding** connects an exchange to a queue according to the exchange's routing rules. Consumers process queue deliveries and can acknowledge them explicitly.

## Why it matters

It separates how work is routed from which workers receive it, useful when different job types or subscribers need separate queues. Its reliability depends on queue, publishing and acknowledgement choices.

## Everyday analogy

A sorting office uses routing labels to place parcels into regional bins. Couriers pick from their bin and report delivery. A receipt from the sorting office is not a signature from the final recipient.

## Follow a booking request

1. Publish a confirmed booking event with an appropriate routing key to an exchange.
2. Bind separate queues for the receipt and reporting teams. Verify that missing or wrong bindings do not silently drop critical messages unnoticed.
3. Use publisher confirms for broker acceptance where needed, and separate that from consumer acknowledgements after durable work.
4. Bound each worker's prefetch, the number of deliveries it may have waiting unacknowledged, and use a defined recovery policy for failed processing.

## Worked example

Four workers with prefetch 20 can each hold up to 20 unacknowledged deliveries under the usual per-consumer configuration, roughly 80 total. This improves throughput only if the workers and downstream systems can handle it; a slow task can leave many deliveries waiting invisibly behind it.

## Design tradeoffs and production signals

Choose queue types and persistence against your failure objectives. Watch ready and unacknowledged messages, confirms, unroutable publishes, redeliveries and processing age. Do not mistake a consumer ack for a publisher confirm or assume one queue guarantees the order of side effects when several workers run.

## Practice

The producer got a publisher confirm. Can the user assume a receipt was sent?

<details>
<summary>Worked answer</summary>

No. It speaks to broker acceptance under the selected routing and durability contract. The receipt worker still has to process and record the result.

</details>

[Primary reading](https://www.rabbitmq.com/docs/confirms)
