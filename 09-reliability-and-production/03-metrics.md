# Metrics

[Previous lesson](02-structured-logging.md) · [Module index](README.md) · [Next lesson](04-distributed-tracing.md)

## What it means

A **metric** is a numerical measurement collected over time. A **counter** accumulates events, a **gauge** represents a value that can rise or fall, and a **histogram** records the distribution of measurements in ranges.

## Why it matters

Metrics show whether a service is serving users well and whether a resource is close to its limit. An average can hide a small but important group of slow requests.

## Everyday analogy

A theater counts tickets sold, tracks people currently waiting, and records wait lengths in intervals. Each instrument answers a different question.

## Follow a booking request

1. Count valid checkout attempts and successes by route and region.
2. Measure in-flight work and DB pool wait separately.
3. Use a latency distribution to inspect the slow end. A p95 means roughly 95% of observations are at or below that value under the measurement method.
4. Use bounded labels like route template and region rather than customer or raw URL IDs.

## Worked example

Of 1,000 requests, 980 take 100 ms and 20 take 5 seconds. Mean latency is 198 ms, while roughly 2% endure five seconds. A useful threshold-based measure can show exactly the share within a stated goal; choose percentiles and bucket boundaries with that purpose.

## Design tradeoffs and production signals

Define units, populations, time windows and missing data. Avoid averaging percentiles from servers; aggregate appropriate distributions where supported. Observe telemetry volume and cardinality, and compare alerts with customer-visible impact.

## Practice

Does a 0 on a dashboard prove no errors occurred?

<details>
<summary>Worked answer</summary>

Not by itself. A scrape, exporter or filter may have failed. Check the presence of eligible traffic and telemetry before interpreting zero as healthy.

</details>

[Primary reading](https://opentelemetry.io/docs/concepts/signals/metrics/)
