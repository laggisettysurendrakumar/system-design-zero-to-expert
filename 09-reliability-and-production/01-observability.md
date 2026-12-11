# Observability

[Module index](README.md) · [Next lesson](02-structured-logging.md)

## What it means

**Observability** is the ability to investigate what a running system is doing from the signals it produces. Metrics show patterns, logs record happenings, and traces connect parts of one operation across systems.

## Why it matters

A slow checkout can come from DNS, an application queue, a database lock, or a payment provider. Knowing that customers are waiting is not the same as knowing where time went.

## Everyday analogy

A theater can count people in line, write down noteworthy incidents, and follow one ticket through each desk. All three observations are useful, but none explains every problem alone.

## Follow a booking request

1. Measure checkout success and latency from the customer's perspective.
2. Tag a request trace with the service and release, without storing customer data in public telemetry.
3. Compare time spent in queue, database acquisition, execution and provider calls.
4. Confirm the suspected cause with a separate signal before changing the system.

## Worked example

SQL execution is normally 5 ms, but checkout jumped from 100 to 600 ms. Trace data attributes 450 ms to waiting for a pooled connection. Logs show new report workers started holding connections during formatting. Slow SQL is not the first hypothesis to test.

## Design tradeoffs and production signals

Instrument outcomes, not only infrastructure. Use consistent identifiers and definitions. Keep costs bounded, avoid secrets and personal data, and test that operators can answer an unfamiliar question. A pretty dashboard cannot make missing measurements appear.

## Practice

CPU is low but users report timeouts. Is that contradictory?

<details>
<summary>Worked answer</summary>

No. A service can wait on held connections, locks or remote dependencies without using much CPU. Inspect user-facing latency and dependency traces.

</details>

[Primary reading](https://sre.google/sre-book/monitoring-distributed-systems/)
