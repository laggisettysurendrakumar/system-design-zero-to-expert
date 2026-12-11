# Distributed Tracing

[Previous lesson](03-metrics.md) · [Module index](README.md) · [Next lesson](05-opentelemetry.md)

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

## Design tradeoffs and production signals

Use standard context propagation and consistent span names. Clock differences can make timestamps look odd; prefer local elapsed measurements and causal connections. Watch missing spans, sampling bias, collector loss and latency impact. A span marked OK can still miss a business invariant.

## Practice

Why can adding every span’s duration overestimate the user’s wait?

<details>
<summary>Worked answer</summary>

Some spans run in parallel, and parent spans often include children. Follow the critical sequence rather than counting overlapping time twice.

</details>

[Primary reading](https://opentelemetry.io/docs/concepts/signals/traces/)
