# Centralized Logging Platform

[Previous case](16-api-gateway.md) · [Case index](README.md) · [Next case](18-distributed-cache.md)

**Before you start.** Recognize structured log fields, a trace ID and a retention window.

**Learning objective.** Keep incident search available during an ingestion surge and make missing evidence visible.

## What we are building

A logging platform collects structured events from many workloads, stores them and makes them searchable according to retention and access policies. Its design must keep the product working even if telemetry is delayed or rejected.

## Scope and promises

Support error search, trace correlation and separate protected audit streams. Assume 50,000 events/s peak, typical size 400 bytes, and 14 days of searchable operational data. Sensitive data should not be collected merely because it could be useful someday.

## Size the first version

Peak raw ingestion is around 20 MB/s. If sustained all day, about 1.728 TB/day before compression, indexing and replicas. A 14-day budget at sustained peak would exceed 24 TB raw. Sample or aggregate low-value signals and size against observed workload, not optimistic retention.

## API and stored state

Collectors accept structured, validated batches by service identity. Store permitted records under time and workload partitions. Provide scoped queries by time, service, severity and correlation ID. Keep different durability plans for operational logs and regulated audit records.

## Follow the request

1. Apps create structured events with bounded fields, dropping secrets at source.
2. Agents buffer a limited amount; processors validate, redact and route events to tiered storage or search indexes.
3. Query via authenticated role-scoped access and trace links. Keep costly broad queries from consuming all ingestion capacity.
4. Observe ingestion loss and query completeness and run storage recovery drills.

## Failure and recovery

A search index is down for 15 minutes at 20 MB/s. It would need about 18 GB of raw buffer to retain everything at that rate. Choose bounded retention or spill for allowed operational data, and ensure a separately required audit path has its own verified durability. Never claim full log coverage when drops occurred.

## High-level design (HLD)

A collector receives structured records close to each cinema workload. It validates permitted fields and removes unnecessary personal data before buffering. A durable stream decouples arrival from indexing. Search workers build time-bounded indexes. The query service applies access scope and cost limits before reading them. Separate operational diagnostics from records requiring stricter durability. If the diagnostic pipeline slows, a bounded local queue should expose dropped counts without blocking every ticket purchase.

```mermaid
flowchart TD
  A["Application emitters"] --> B["Collector and field validation"]
  B --> C["Rejected and dropped counters"]
  B --> D["Durable event stream"]
  D --> E["Indexing workers"]
  E --> F["Scoped searchable partitions"]
  F --> G["Scoped query API"]
  G --> H["Results and coverage watermark"]
```

## Low-level design (LLD) and data model

Use Event(sourceId, eventId, occurredAt, receivedAt, service, severity, traceId, category, schemaVersion). Stable source and event IDs let replay avoid duplicate results. Keep event time and receipt time so delayed records are explainable. Partition by bounded time ranges and workload, index frequent filters and avoid making each trace ID a separate partition. Store an indexing checkpoint only after durable writes. A search response includes its covered interval, indexing watermark and any unavailable partitions.

## Cinema walkthrough

1. A cinema buyer reports that checkout hung. Support obtains the operation reference and narrows the search to the release, region and time interval.
2. The gateway reports a timeout while Booking records a successful commit. The trace connects the two requests. Confirm the booking from its durable record before advising the buyer.
3. An indexing worker was offline for four minutes. Mark recent searches incomplete, replay the retained interval and compare source counts with searchable IDs before clearing the warning.

**Compare another domain.** A parcel network receives scans from terminals that reconnect hours later. Searching only by arrival time can hide a morning scan from a morning investigation. Show both times and a freshness indicator for the relevant depot.

## Cost model and scaling stages

Fourteen days at sustained peak produce 24.192 TB raw in decimal units. If compression reduces bytes to one third and two copies are retained, payload storage is about 16.128 TB before index overhead. At a hypothetical 0.02 units per GB-month that is 322.56 units per month. A four-minute indexing pause adds 4.8 GB of raw backlog.

1. **Start.** Start with a small allowed schema, bounded ingestion queues and scoped time-range searches.
2. **Scale.** Separate ingest from search capacity and move older partitions to cheaper storage after measuring query demand.
3. **Recover.** Replay only the missing interval, deduplicate by source and event ID and report irrecoverable gaps explicitly. Never infer a successful booking from missing error logs.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
received = [("api",1),("api",2),("api",2),("worker",1)]
expected = {("api",1),("api",2),("worker",1),("worker",2)}
print(len(received),len(set(received)),sorted(expected-set(received)))
```

Expected output

```text
4 3 [('worker', 2)]
```

The raw count matches the expected count even though one event is missing. In Lab 19 follow the same trace across two processes and distinguish its shared trace ID from each record’s unique identity.

## Tradeoffs and production signals

Set retention by operational need and privacy requirements. Choose compression and tiering from query history. Track drop counts, lag, per-tenant costs and query saturation. Prevent a noisy service from filling all buffers. Test access and deletion, not just searches.

## Practice

What should applications do when the logging destination is slow?

<details>
<summary>Worked answer</summary>

Usually apply bounded buffering, backoff and safe omission for low-value telemetry. Critical audit requirements need an explicitly reliable fallback or a designed stop policy, not an unbounded memory queue.

</details>

## Interview scenario

A search returns no errors for the last ten minutes. How do you distinguish recovery from telemetry loss?

<details>
<summary>Worked answer</summary>

Check independent request counts, collector drops, stream progress and the newest searchable event per service. Use a controlled test record and report the interval as incomplete until the pipeline is verified.

</details>

## What to remember

A search result needs evidence of coverage. Account for late, duplicate and missing records as well as storage cost.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Further reading](https://opentelemetry.io/docs/collector/)
