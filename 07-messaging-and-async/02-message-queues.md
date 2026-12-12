# Message Queues

[Previous lesson](01-synchronous-vs-asynchronous.md) · [Module index](README.md) · [Next lesson](03-publish-subscribe.md)

**Before you start.** Read rates in jobs per second.

**Learning objective.** Calculate backlog recovery and choose when a worker should acknowledge a job.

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

## Decision walkthrough — Receive receipt job

Cinema PDF workers complete 40 jobs per second. At 60 new jobs per second for two minutes, 2,400 accumulate. When arrivals fall to 25, only 15 completions per second are available for old work. Clearing the backlog takes 160 seconds. Track the oldest uncompleted receipt as well as queue length. A single stuck job can violate its deadline while the total looks small.

```mermaid
flowchart TD
  A["Receive receipt job"] --> B{"Verified PDF already stored?"}
  B -->|Yes| C["Acknowledge job"]
  B -->|No| D["Generate and persist PDF"]
  D --> E{"Storage verified?"}
  E -->|Yes| C
  E -->|No| F["Leave retryable or quarantine"]
```

**A second domain.** A repair desk assigns each laptop to one technician. If a technician goes offline after repair but before updating the ticket, the next technician checks the repair record before repeating the work.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
backlog = 0
for rate,seconds in [(60,120),(25,60),(25,100)]:
    backlog = max(0,backlog+(rate-40)*seconds)
    print(backlog,end=" ")
```

Expected output

```text
2400 1500 0
```

The fluid model assumes equal work per job. Lab 12 demonstrates worker acknowledgment. Pause a worker conceptually and decide which delivered jobs remain eligible for redelivery.

## Design tradeoffs and production signals

Use queues for work that can wait and needs bounded reliable scheduling. Define message durability, attempt timeouts, acknowledgement, expiry and dead-letter policy. Measure oldest outstanding work, processing time, redeliveries, and success rate rather than assuming low queue depth is success.

## Practice

A worker receives a job and acknowledges it immediately. It then crashes before doing the job. What might happen?

<details>
<summary>Worked answer</summary>

The broker may regard the job as finished and never redeliver it. Acknowledge after the required durable work if losing it is unacceptable, and make redelivery safe.

</details>

## Interview scenario

Would doubling queue storage reduce the time customers wait?

<details>
<summary>Worked answer</summary>

It delays overflow without increasing completion rate. Add workers only if rendering and storage can handle them, or cap intake and provide realistic completion estimates.

</details>

## What to remember

Queue capacity absorbs bursts. Spare processing capacity drains them.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/queue-based-load-leveling)
