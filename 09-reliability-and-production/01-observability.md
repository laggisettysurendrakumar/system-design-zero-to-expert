# Observability

[Module index](README.md) · [Next lesson](02-structured-logging.md)

**Before you start.** Recognize a customer request and a backend dependency.

**Learning objective.** Turn a checkout symptom into a testable explanation using several signals.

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

## Decision walkthrough — Checkout failures rise

The cinema’s success rate falls from 99.9% to 98% after deployment. At 10,000 attempts that means 200 failures instead of ten. Split by release and region. A high failure rate on the new release suggests a comparison, not a cause. Inspect slow traces for time spent borrowing connections and check related logs for acquisition timeouts. Reduce rollout exposure and verify whether the customer metric improves. Watch older versions too in case all versions share an exhausted database.

```mermaid
flowchart TD
  A["Checkout failures rise"] --> B{"Evidence isolates a recent release?"}
  B -->|Yes| C["Pause rollout and verify recovery"]
  B -->|No| D["Compare dependency spans and error logs"]
  D --> E{"Regression tied to release?"}
  E -->|Yes| C
  E -->|No| F["Investigate shared dependency"]
```

**A second domain.** A parcel service reports low CPU but rising delivery delays. Compare accepted parcels with completed deliveries and inspect the oldest waiting jobs. A healthy web server cannot establish that orders are leaving the warehouse.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
groups = {"old":(9000,9),"new":(1000,191)}
for name,(total,bad) in groups.items():
    print(name,round(100*bad/total,2),end=" ")
```

Expected output

```text
old 0.1 new 19.1
```

Two percent overall hides a much worse experience for the new cohort. Lab 19 lets you follow individual calls. Match comparable traffic before inferring a release effect.

## Design tradeoffs and production signals

Instrument outcomes, not only infrastructure. Use consistent identifiers and definitions. Keep costs bounded, avoid secrets and personal data, and test that operators can answer an unfamiliar question. A pretty dashboard cannot make missing measurements appear.

## Practice

CPU is low but users report timeouts. Is that contradictory?

<details>
<summary>Worked answer</summary>

No. A service can wait on held connections, locks or remote dependencies without using much CPU. Inspect user-facing latency and dependency traces.

</details>

## Interview scenario

Why did the team miss a failure despite green server dashboards?

<details>
<summary>Worked answer</summary>

A status check may exercise only the front door. Measure confirmed outcomes, timeouts and missing receipts separately. Add a controlled synthetic journey and compare it with real customer traffic.

</details>

## What to remember

Start with an observable user outcome and use independent evidence to test the suspected cause.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://sre.google/sre-book/monitoring-distributed-systems/)
