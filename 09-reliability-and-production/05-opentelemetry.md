# OpenTelemetry

[Previous lesson](04-distributed-tracing.md) · [Module index](README.md) · [Next lesson](06-slis.md)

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

## Design tradeoffs and production signals

Use supported instrumentation first and add application-specific spans where business meaning is missing. Limit sensitive attributes, cardinality and queues. Observe collector CPU/memory, export errors, time lag and drops. Backend selection, retention, dashboards and alerting remain separate design choices.

## Practice

Does installing OTel automatically give a correct “booking success” metric?

<details>
<summary>Worked answer</summary>

No. Automatic instrumentation can capture HTTP results, but the team must define what a successful booking means and measure that outcome explicitly.

</details>

[Primary reading](https://opentelemetry.io/docs/concepts/)
