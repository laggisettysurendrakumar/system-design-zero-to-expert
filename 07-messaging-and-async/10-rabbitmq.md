# RabbitMQ

[Previous lesson](09-event-streams.md) · [Module index](README.md) · [Next lesson](11-azure-service-bus.md)

**Before you start.** Distinguish a producer from a worker.

**Learning objective.** Trace routing to a queue and distinguish publisher confirmation from consumer acknowledgment.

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

## Decision walkthrough — Publish booking event

The cinema publishes booking.confirmed to an exchange. A receipt queue and an analytics queue each have a matching binding. The exchange routes a copy to each. One receipt worker stores the PDF and acknowledges its delivery. Analytics may still be behind. Confirming publication cannot tell the buyer that the PDF exists. Detect unroutable publications explicitly, verify bindings and retry with the same event ID after correcting the route.

```mermaid
flowchart TD
  A["Publish booking event"] --> B{"Matching queue bound?"}
  B -->|Yes| C["Route to matching queues"]
  B -->|No| D["Review unroutable event"]
  D --> E{"Binding restored and replay authorized?"}
  E -->|Yes| C
  E -->|No| F["Retain for investigation"]
```

**A second domain.** A repair center routes urgent jobs to a dedicated queue. Five workers with a prefetch of ten can hold up to 50 unacknowledged deliveries under a per-worker limit. A slow worker can keep jobs away from free peers. Reduce prefetch and measure throughput before changing every queue.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
bindings = {"receipt":"booking.confirmed","stats":"booking.confirmed","void":"booking.cancelled"}
for event in ["booking.confirmed","booking.unknown"]:
    print([q for q,key in bindings.items() if event==key],end=" ")
```

Expected output

```text
['receipt', 'stats'] []
```

The model uses exact routing keys like a direct exchange. The second publication has no destination. Lab 12 shows the worker side. Identify which acknowledgment belongs to processing and which evidence must come from the publisher.

## Design tradeoffs and production signals

Choose queue types and persistence against your failure objectives. Watch ready and unacknowledged messages, confirms, unroutable publishes, redeliveries and processing age. Do not mistake a consumer ack for a publisher confirm or assume one queue guarantees the order of side effects when several workers run.

## Practice

The producer got a publisher confirm. Can the user assume a receipt was sent?

<details>
<summary>Worked answer</summary>

No. It speaks to broker acceptance under the selected routing and durability contract. The receipt worker still has to process and record the result.

</details>

## Interview scenario

A worker finishes a PDF and crashes before acknowledging. How should the replacement respond?

<details>
<summary>Worked answer</summary>

Look up the receipt by stable ID, verify the stored file and acknowledge if complete. Otherwise rebuild safely. Avoid assuming a redelivery always represents unfinished work.

</details>

## What to remember

Verify routing, broker acceptance and business completion independently.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://www.rabbitmq.com/docs/confirms)
