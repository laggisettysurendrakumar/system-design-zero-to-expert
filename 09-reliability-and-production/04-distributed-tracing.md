# Distributed Tracing

[Previous lesson](03-metrics.md) · [Module index](README.md) · [Next lesson](05-opentelemetry.md)

**Before you start.** Read start and finish times.

**Learning objective.** Find the critical path without counting overlapping calls twice.

## What it means

A **distributed trace** follows an operation through multiple systems. A **span** represents one timed piece of work, such as an HTTP request or database call. **Context propagation** carries identifying information so related spans can be connected.

## Why it matters

A user's 700 ms checkout includes several services. A trace can reveal the critical path and whether the time was spent waiting for a dependency, doing work or retrying.

## Everyday analogy

A luggage tag follows a suitcase through several airports; each station adds a record of what it did. Without a shared tag the stations have records but can't reliably connect them.

## Follow a booking request

1. Start a trace at the booking entry point and create a span for relevant operations.
2. Propagate valid trace context across supported requests and messaging boundaries; use links where asynchronous work belongs to more than one origin.
3. Record meaningful durations and results, avoiding secrets and personal data.
4. Sample to control overhead, then use traces alongside aggregate metrics because a small sample can miss important groups.

## Worked example

Checkout waits for Catalog and Payment in parallel at 80 and 220 ms. The dependency portion of the critical path is about 220 ms, not 300 ms. Add serial work and orchestration overhead separately. A long background receipt span need not block the checkout response.

## Decision walkthrough — Inspect slow trace

The cinema’s checkout trace lasts 600 ms. Between 50 and 350 ms it loads the catalog. Between 50 and 450 ms it checks inventory concurrently. Payment runs from 450 to 570 ms. The child durations sum to 820 ms because two overlap. The union covers 520 ms. Investigate the remaining 80 ms in the parent. Shortening catalog by 100 ms would not change the path while inventory still finishes last.

```mermaid
flowchart TD
  A["Inspect slow trace"] --> B{"Critical span identified?"}
  B -->|Yes| C["Measure candidate improvement"]
  B -->|No| D["Check overlap and missing spans"]
  D --> E{"Blocking dependency located?"}
  E -->|Yes| C
  E -->|No| F["Instrument unaccounted time"]
```

**A second domain.** A travel site queries two airlines in parallel and waits for both. Improving the faster airline cannot lower completion time unless it also reduces contention. A partial-results policy may allow the site to return earlier.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
calls = [(50,350),(50,450),(450,570)]
busy = {ms for start,end in calls for ms in range(start,end)}
print(sum(b-a for a,b in calls),len(busy),600-len(busy))
```

Expected output

```text
820 520 80
```

The millisecond set represents covered time in a tiny example. For long traces merge sorted intervals. Lab 19 shows two ASP.NET processes sharing a trace. Look for the parent-child relationship and gaps.

## Design tradeoffs and production signals

Use standard context propagation and consistent span names. Clock differences can make timestamps look odd; prefer local elapsed measurements and causal connections. Watch missing spans, sampling bias, collector loss and latency impact. A span marked OK can still miss a business invariant.

## Practice

Why can adding every span’s duration overestimate the user’s wait?

<details>
<summary>Worked answer</summary>

Some spans run in parallel, and parent spans often include children. Follow the critical sequence rather than counting overlapping time twice.

</details>

## Interview scenario

A trace ends before receipt processing. How do you follow the job?

<details>
<summary>Worked answer</summary>

Propagate approved trace context across the message boundary and record the job identity. Use a linked processing span where a new trace better describes delayed work. Inspect sampling before assuming nothing happened.

</details>

## What to remember

Follow the longest dependent path and explain overlap before optimizing a slow-looking span.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://opentelemetry.io/docs/concepts/signals/traces/)
