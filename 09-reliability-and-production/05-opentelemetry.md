# OpenTelemetry

[Previous lesson](04-distributed-tracing.md) · [Module index](README.md) · [Next lesson](06-slis.md)

**Before you start.** Recognize a trace, a span and a service name.

**Learning objective.** Locate lost telemetry between instrumentation and the query backend.

## What it means

**OpenTelemetry (OTel)** provides specifications and tools to generate, collect and export telemetry such as traces, metrics and logs. An **SDK** runs with the application; a **Collector** can receive, process and export data. OTel is not itself a full storage and dashboard backend.

## Why it matters

A standard vocabulary and export format help services share trace context and let teams switch or combine telemetry backends. Instrumentation still needs decisions about privacy, costs, sampling and signal quality.

## Everyday analogy

A postal standard defines how to label and route parcels, while warehouses and dashboards serve different purposes. A proper label helps delivery, not the value or safety of what is inside the parcel.

## Follow a booking request

1. Instrument the Booking API and its database client with a compatible SDK.
2. Assign stable service and deployment metadata, and propagate context across services.
3. Send signals to a configured Collector and export only allowed fields to the chosen backend.
4. Verify traces cross the HTTP or messaging boundary, then simulate exporter failure and check that telemetry overload doesn't break checkout.

## Worked example

A collector drops 10% of spans during a surge. The backend still shows some examples; incomplete traces can hide the path responsible for slow requests. Compare collector drop counters, coverage, and aggregate latency before drawing conclusions from a few traces.

## Decision walkthrough — Find missing trace

The cinema instruments its API and database client. The SDK records spans and a processor batches them for export. A collector can receive and route them to a backend. If the cinema sees 1,000 requests per minute at 10% independent head sampling, expect roughly 100 sampled traces, not exactly 100. If only five reach the backend, compare SDK drops, exporter failures and collector acceptance before increasing sampling. Protect checkout with bounded queues.

```mermaid
flowchart TD
  A["Find missing trace"] --> B{"Trace visible in backend?"}
  B -->|Yes| C["Inspect linked spans"]
  B -->|No| D["Check sampling and export pipeline"]
  D --> E{"Verified test trace delivered?"}
  E -->|Yes| C
  E -->|No| F["Inspect dropped batches and configuration"]
```

**A second domain.** A logistics company changes its tracing backend. Keeping common service names and operation attributes lets the team compare routes across the migration. Test one known synthetic shipment through both paths before removing the earlier exporter.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
generated = 1000
selected = len(range(0,generated,10))
dropped = 12
print(selected,selected-dropped,round(100*dropped/selected,1))
```

Expected output

```text
100 88 12.0
```

Selecting every tenth request is deterministic for this exercise. Twelve percent of selected traces were dropped. Lab 19 provides real propagation across processes. Check that both processes contribute spans under the same trace identity.

## Design tradeoffs and production signals

Use supported instrumentation first and add application-specific spans where business meaning is missing. Limit sensitive attributes, cardinality and queues. Observe collector CPU/memory, export errors, time lag and drops. Backend selection, retention, dashboards and alerting remain separate design choices.

## Practice

Does installing OTel automatically give a correct “booking success” metric?

<details>
<summary>Worked answer</summary>

No. Automatic instrumentation can capture HTTP results, but the team must define what a successful booking means and measure that outcome explicitly.

</details>

## Interview scenario

Should trace samples determine exact checkout availability?

<details>
<summary>Worked answer</summary>

Use complete eligible outcome counters for the denominator. Sampling and export loss may bias trace results. Use traces to investigate the failure classes that counters expose.

</details>

## What to remember

OpenTelemetry standardizes instrumentation and transport. Verify recording, propagation, export and storage independently.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://opentelemetry.io/docs/concepts/)
