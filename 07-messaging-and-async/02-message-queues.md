# Message Queues

[Previous lesson](01-synchronous-vs-asynchronous.md) · [Module index](README.md) · [Next lesson](03-publish-subscribe.md)

## What it means

A **message queue** holds work for consumers to collect. A **producer** submits the message and a **consumer** processes it. A **broker** manages the transfer. An **acknowledgement** tells the broker the consumer has reached the outcome required by its processing policy.

## Why it matters

Queues balance short bursts and let producers and workers run at different speeds. They do not create worker capacity, and delivery does not mean the job succeeded.

## Everyday analogy

A kitchen hangs orders on a rail. Staff take orders as they have room. If the oven fails, the rail holds work for a while. Diners still need an answer if orders get too old.

## Follow a booking request

1. After a booking commits, publish a receipt-generation job with an ID through the outbox.
2. Workers take jobs according to the queue's delivery rules. In a competing consumer setup, one worker processes a given delivery attempt.
3. Generate the receipt using a stable identity and record the durable result before acknowledging.
4. If a worker dies before acknowledgement, another may receive the same job. Handle repeated delivery without creating a second receipt.

## Worked example

Jobs arrive at 120/s and workers collectively finish 100/s. Ignoring retries, backlog grows by 20 jobs every second, or 1,200 jobs in a minute. If new arrivals fall to 80/s, the spare 20/s takes another minute to drain that backlog under the same assumptions.

## Design tradeoffs and production signals

Use queues for work that can wait and needs bounded reliable scheduling. Define message durability, attempt timeouts, acknowledgement, expiry and dead-letter policy. Measure oldest outstanding work, processing time, redeliveries, and success rate rather than assuming low queue depth is success.

## Practice

A worker receives a job and acknowledges it immediately. It then crashes before doing the job. What might happen?

<details>
<summary>Worked answer</summary>

The broker may regard the job as finished and never redeliver it. Acknowledge after the required durable work if losing it is unacceptable, and make redelivery safe.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/queue-based-load-leveling)
