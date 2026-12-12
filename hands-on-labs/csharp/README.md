# C# system design labs

Work through the examples in order. Each released lab has a dedicated guide, runnable source and a check demonstrating the system design property it claims. Use .NET 10 unless a lab states otherwise. Start with synthetic local data; broker or database labs will spell out additional requirements.

| Lab | Build | Verify |
| --- | --- | --- |
| 01 | [Booking REST API](01-rest-api/README.md) | A repeated request returns the same hold; only one concurrent caller wins a seat. |
| 02 | [JWT authentication web app](02-jwt-auth/README.md) | A valid token still requires scope and booking ownership. |
| 03 | [NGINX load balancing](03-nginx-load-balancing/README.md) | One proxy distributes reads and serves them after one instance stops. |
| 04 | [YARP reverse proxy](04-reverse-proxy/README.md) | Route two kinds of reads and verify catalog still works after inventory stops. |
| 05 | [Distributed Redis rate limiter](05-distributed-rate-limiter/README.md) | Two processes share four permits; Redis outage yields 503. |
| 06 | [Redis cache-aside](06-redis-caching/README.md) | A Redis hit saves a source read, expiry reloads, and an outage falls back within a limit. |
| 07 | [Cache stampede prevention](07-cache-stampede/README.md) | Sixteen cold readers share one load instead of sixteen. |
| 08 | [PostgreSQL indexing](08-postgres-indexing/README.md) | Validate equal query results and inspect the change in actual execution plans. |
| 09 | [PostgreSQL transaction isolation](09-postgres-transaction-isolation/README.md) | Compare real snapshots and verify a serializable transaction aborts write skew. |
| 10 | [PostgreSQL streaming replication](10-postgres-replication/README.md) | Observe a read-only standby, primary write during outage, and catch-up. |
| 11 | [Kafka producer and consumer](11-kafka-producer-consumer/README.md) | Real Kafka; replay, committed progress and an independent group. |
| 12 | [RabbitMQ processing](12-rabbitmq-processing/README.md) | Real broker confirms, acknowledgement, requeue and dead-letter routing. |
| 13 | [Idempotent consumer](13-idempotent-consumer/README.md) | Broker redelivery with one durable PostgreSQL effect per event. |
| 14 | [Transactional outbox](14-transactional-outbox/README.md) | Real PostgreSQL and RabbitMQ; durable intent, confirmed replay, one effect. |
| 15 | [Booking Saga pattern](15-saga-pattern/README.md) | Two stores, compensation, and recovery at independently committed boundaries. |
| 16 | [Polly circuit breaker](16-polly-circuit-breaker/README.md) | Open, short-circuit, half-open and recover using an injected clock. |
| 17 | [CQRS](17-cqrs/README.md) | Show a committed hold before the read model catches up. |
| 18 | [Event sourcing](18-event-sourcing/README.md) | Guard competing appends and compare full replay with snapshot plus tail. |
| 19 | [OpenTelemetry tracing](19-opentelemetry-tracing/README.md) | Reconstruct the HTTP parent chain from spans exported by two processes. |
| 20 | [Docker microservices](20-docker-microservices/README.md) | Two non-root containers; a private catalog and an observed outage and recovery. |
| 21 | [Kubernetes deployment](21-kubernetes-deployment/README.md) | Real local cluster: two ready pods, replacement, rollout and rollback. |
| 22 | [Feature flags](22-feature-flags/README.md) | Cohort and exclusion rules; disable and restore a preview without restarting. |
| 23 | [k6 load testing](23-k6-load-testing/README.md) | Run a small local smoke profile, then verify that synthetic 503s fail the thresholds. |

See the [implementation roadmap](../README.md) and [C# capstones](../../capstone-projects/csharp/README.md).
