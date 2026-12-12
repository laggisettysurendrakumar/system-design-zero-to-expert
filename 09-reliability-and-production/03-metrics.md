# Metrics

[Previous lesson](02-structured-logging.md) · [Module index](README.md) · [Next lesson](04-distributed-tracing.md)

**Before you start.** Know rates, counts and percentiles.

**Learning objective.** Choose counters, gauges and histograms and estimate label growth.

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

## Decision walkthrough — Choose latency measurement

The cinema counts completed requests with a counter, tracks currently running checkouts with a gauge and records duration in histogram buckets. A counter supports changes over time. A gauge can fall as work completes. Histogram buckets let operators estimate how many responses met the 800 ms deadline. Avoid a booking ID label. A million IDs can create a million distinct time series even before adding region or status. Use traces for individual examples.

```mermaid
flowchart TD
  A["Choose latency measurement"] --> B{"Bounded labels?"}
  B -->|Yes| C["Record histogram"]
  B -->|No| D["Move individual IDs to traces"]
  D --> E{"Remaining labels bounded?"}
  E -->|Yes| C
  E -->|No| F["Review metric design"]
```

**A second domain.** A courier tracks deliveries by depot and outcome. Ten depots and four outcomes create up to 40 combinations. Adding 365 daily labels would multiply that to 14,600. Time already belongs on the measurement axis.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
samples = [90,220,790,800,801,1200]
print([sum(x<=bound for x in samples) for bound in [200,800,1500]])
```

Expected output

```text
[1, 4, 6]
```

These counts are cumulative. Four of six calls completed within 800 ms, including the exact boundary. Adding all buckets would count some calls repeatedly. Use Lab 19 to inspect one example behind an aggregate.

## Design tradeoffs and production signals

Define units, populations, time windows and missing data. Avoid averaging percentiles from servers; aggregate appropriate distributions where supported. Observe telemetry volume and cardinality, and compare alerts with customer-visible impact.

## Practice

Does a 0 on a dashboard prove no errors occurred?

<details>
<summary>Worked answer</summary>

Not by itself. A scrape, exporter or filter may have failed. Check the presence of eligible traffic and telemetry before interpreting zero as healthy.

</details>

## Interview scenario

Can you average the p95 of each instance to obtain the fleet p95?

<details>
<summary>Worked answer</summary>

No. Different traffic volumes and distributions make that invalid. Merge compatible histogram counts and calculate the fleet percentile from the combined distribution.

</details>

## What to remember

Use bounded labels for aggregation and pick useful latency buckets before an incident.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://opentelemetry.io/docs/concepts/signals/metrics/)
