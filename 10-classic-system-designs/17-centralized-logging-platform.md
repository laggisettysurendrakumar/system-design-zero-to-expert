# Centralized Logging Platform

[Previous case](16-api-gateway.md) · [Case index](README.md) · [Next case](18-distributed-cache.md)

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

## Tradeoffs and production signals

Set retention by operational need and privacy requirements. Choose compression and tiering from query history. Track drop counts, lag, per-tenant costs and query saturation. Prevent a noisy service from filling all buffers. Test access and deletion, not just searches.

## Practice

What should applications do when the logging destination is slow?

<details>
<summary>Worked answer</summary>

Usually apply bounded buffering, backoff and safe omission for low-value telemetry. Critical audit requirements need an explicitly reliable fallback or a designed stop policy, not an unbounded memory queue.

</details>

[Further reading](https://opentelemetry.io/docs/collector/)
