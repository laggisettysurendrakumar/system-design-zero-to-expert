# Backpressure

[Previous lesson](12-azure-event-hubs.md) · [Module index](README.md) · [Next lesson](14-dead-letter-queues.md)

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

## Design tradeoffs and production signals

Choose limits around business deadlines and downstream headroom. Monitor oldest job age, waiting and active jobs, rejected work, dependency errors, and time to recover. Scale workers only if their dependency can take the extra load. Avoid retry storms when admission control starts rejecting requests.

## Practice

The number of messages in the queue is small but the oldest is two hours old. Can you assume customers are unaffected?

<details>
<summary>Worked answer</summary>

No. A stalled partition, an unprocessable job, or low traffic masking failures can leave important work stuck. Measure age by job type and trace actual completion.

</details>

[Primary reading](https://sre.google/sre-book/handling-overload/)
