# Backpressure

[Previous lesson](12-azure-event-hubs.md) · [Module index](README.md) · [Next lesson](14-dead-letter-queues.md)

**Before you start.** Convert arrival and completion rates into queue growth.

**Learning objective.** Select a response when producers outrun consumers.

## What it means

**Backpressure** is a signal or rule that slows producers or intake when downstream work cannot keep up. It keeps queues, memory or in-flight requests from growing without bound.

## Why it matters

A queue is a buffer, not extra throughput. If jobs arrive faster than workers can finish, waiting time grows. Backpressure trades some immediate acceptance for a system that can keep meeting useful deadlines.

## Everyday analogy

A restaurant stops taking new orders temporarily when the kitchen is full. Writing orders on more paper won't cook them faster; it simply makes people wait longer.

## Follow a booking request

1. Measure receipt job age and the PDF workers' ability to finish within the agreed window.
2. Cap active jobs and broker prefetch. Limit concurrency to the database or provider, not just available CPU.
3. Tell producers to slow down, defer nonessential features, or reject new optional work at a clear threshold. Give retry guidance only when it is meaningful.
4. Recover gradually rather than releasing every waiting job at once. Protect confirmed booking work from optional report generation.

## Worked example

If workers finish 150 jobs/s while producers send 200/s, the backlog grows 50/s. Doubling queue capacity only postpones full utilization. Reducing admissions to 120/s lets the backlog shrink at 30/s, assuming workers retain capacity and priority doesn't interfere.

## Decision walkthrough — New optional preview

Cinema receipt generation accepts 120 jobs per second while workers finish 90. A 900-place empty queue fills in 30 seconds. At full depth the tail waits roughly ten seconds before service under steady first-in order. If customers expect a five-second start, signal pressure before 450 waiting jobs and leave room for variability. Never silently discard an accepted paid receipt. Defer optional previews or limit new work before promising delivery.

```mermaid
flowchart TD
  A["New optional preview"] --> B{"Queue below admission limit?"}
  B -->|Yes| C["Accept preview"]
  B -->|No| D["Signal slowdown and wait briefly"]
  D --> E{"Room before deadline?"}
  E -->|Yes| C
  E -->|No| F["Decline preview"]
```

**A second domain.** A video encoder slows its uploader when temporary storage fills. Dropping optional preview frames can be acceptable while losing a paid original is not. Separate those queues so each can enforce its own policy.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
queue = 0
for rate in [120,120,120,60,60,60]:
    queue = max(0,queue+10*(rate-90))
    print(queue,end=" ")
```

Expected output

```text
300 600 900 600 300 0
```

Each step is ten seconds. Halving input drains the backlog only because output stays at 90. Use the load lab to compare arrival rate, completion rate and latency as demand changes.

## Design tradeoffs and production signals

Choose limits around business deadlines and downstream headroom. Monitor oldest job age, waiting and active jobs, rejected work, dependency errors, and time to recover. Scale workers only if their dependency can take the extra load. Avoid retry storms when admission control starts rejecting requests.

## Practice

The number of messages in the queue is small but the oldest is two hours old. Can you assume customers are unaffected?

<details>
<summary>Worked answer</summary>

No. A stalled partition, an unprocessable job, or low traffic masking failures can leave important work stuck. Measure age by job type and trace actual completion.

</details>

## Interview scenario

Why can adding workers worsen the backlog?

<details>
<summary>Worked answer</summary>

If they contend for the same saturated database, each job may take longer. Measure downstream waits and cap concurrent database calls before increasing workers.

</details>

## What to remember

Tie admission to the promised wait. Keep enough spare capacity to drain existing work.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://sre.google/sre-book/handling-overload/)
