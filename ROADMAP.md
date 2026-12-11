# Curriculum and coverage

The ten themes follow Neo Kim’s System Design — Ultimate Roadmap. The detailed subtopics expand that outline. Cases 12–20 are additional designs. Checked items have lesson text. See [validation status](PROGRESS.md) for review gates.

## 01 Foundations

- [x] [Scalability, Availability and Reliability](01-foundations/01-scalability-availability-and-reliability.md)
- [x] [Vertical vs Horizontal Scaling](01-foundations/02-vertical-and-horizontal-scaling.md)
- [x] [Latency vs Throughput](01-foundations/03-latency-and-throughput.md)
- [x] [CAP Theorem](01-foundations/04-cap-theorem.md)
- [x] [PACELC Theorem and architectural trade-offs](01-foundations/05-pacelc-and-architectural-trade-offs.md)
- [x] [Back-of-the-Envelope Estimation](01-foundations/06-back-of-the-envelope-estimation.md)
- [x] [Functional vs Non-Functional Requirements](01-foundations/07-functional-and-non-functional-requirements.md)
- [x] [Capacity Planning](01-foundations/08-capacity-planning.md)
- [x] [Availability calculations](01-foundations/09-availability-calculations.md)
- [x] [Single Points of Failure](01-foundations/10-single-points-of-failure.md)
- [x] [Stateful vs Stateless Systems](01-foundations/11-stateful-and-stateless-systems.md)

## 02 Networking & APIs

- [x] [DNS and DNS resolution](02-networking-and-apis/01-dns-and-name-resolution.md)
- [x] [TCP vs UDP](02-networking-and-apis/02-tcp-and-udp.md)
- [x] [HTTP and HTTPS](02-networking-and-apis/03-http-and-https.md)
- [x] [TLS and certificate fundamentals](02-networking-and-apis/04-tls-and-certificate-fundamentals.md)
- [x] [HTTP/1.1, HTTP/2 and HTTP/3](02-networking-and-apis/05-http-1-1-http-2-and-http-3.md)
- [x] [REST APIs](02-networking-and-apis/06-rest-apis.md)
- [x] [GraphQL](02-networking-and-apis/07-graphql.md)
- [x] [gRPC](02-networking-and-apis/08-grpc.md)
- [x] [API Gateway](02-networking-and-apis/09-api-gateway.md)
- [x] [WebSockets](02-networking-and-apis/10-websockets.md)
- [x] [Server-Sent Events](02-networking-and-apis/11-server-sent-events.md)
- [x] [Long Polling](02-networking-and-apis/12-long-polling.md)
- [x] [Authentication vs Authorization](02-networking-and-apis/13-authentication-and-authorization.md)
- [x] [JWT](02-networking-and-apis/14-json-web-tokens.md)
- [x] [OAuth 2.0](02-networking-and-apis/15-oauth-2-0.md)
- [x] [OpenID Connect](02-networking-and-apis/16-openid-connect.md)
- [x] [Session-based authentication](02-networking-and-apis/17-session-based-authentication.md)
- [x] [API versioning](02-networking-and-apis/18-api-versioning.md)
- [x] [API pagination](02-networking-and-apis/19-api-pagination.md)
- [x] [API security](02-networking-and-apis/20-api-security.md)
- [x] [Connection pooling](02-networking-and-apis/21-connection-pooling.md)

## 03 Traffic & Delivery

- [x] [Load Balancing](03-traffic-and-delivery/01-load-balancing.md)
- [x] [Layer 4 vs Layer 7 Load Balancers](03-traffic-and-delivery/02-layer-4-vs-layer-7.md)
- [x] [Round Robin](03-traffic-and-delivery/03-round-robin.md)
- [x] [Weighted Round Robin](03-traffic-and-delivery/04-weighted-round-robin.md)
- [x] [Least Connections](03-traffic-and-delivery/05-least-connections.md)
- [x] [IP Hashing](03-traffic-and-delivery/06-ip-hashing.md)
- [x] [Reverse Proxy](03-traffic-and-delivery/07-reverse-proxy.md)
- [x] [Forward Proxy](03-traffic-and-delivery/08-forward-proxy.md)
- [x] [CDN and Edge Computing](03-traffic-and-delivery/09-cdn-and-edge-computing.md)
- [x] [Rate Limiting](03-traffic-and-delivery/10-rate-limiting.md)
- [x] [Token Bucket](03-traffic-and-delivery/11-token-bucket.md)
- [x] [Leaky Bucket](03-traffic-and-delivery/12-leaky-bucket.md)
- [x] [Fixed Window](03-traffic-and-delivery/13-fixed-window.md)
- [x] [Sliding Window](03-traffic-and-delivery/14-sliding-window.md)
- [x] [Consistent Hashing](03-traffic-and-delivery/15-consistent-hashing.md)
- [x] [Health Checks](03-traffic-and-delivery/16-health-checks.md)
- [x] [Global Traffic Management](03-traffic-and-delivery/17-global-traffic-management.md)

## 04 Databases & Storage

- [x] [SQL vs NoSQL](04-databases-and-storage/01-sql-vs-nosql.md)
- [x] [Relational Databases](04-databases-and-storage/02-relational-databases.md)
- [x] [Document Databases](04-databases-and-storage/03-document-databases.md)
- [x] [Key-Value Databases](04-databases-and-storage/04-key-value-databases.md)
- [x] [Graph Databases](04-databases-and-storage/05-graph-databases.md)
- [x] [Wide-Column Databases](04-databases-and-storage/06-wide-column-databases.md)
- [x] [Data Modeling](04-databases-and-storage/07-data-modeling.md)
- [x] [Indexing](04-databases-and-storage/08-indexing.md)
- [x] [B-Tree and LSM Tree fundamentals](04-databases-and-storage/09-b-tree-and-lsm-tree.md)
- [x] [Database Replication](04-databases-and-storage/10-database-replication.md)
- [x] [Leader-Follower Replication](04-databases-and-storage/11-leader-follower-replication.md)
- [x] [Multi-Leader Replication](04-databases-and-storage/12-multi-leader-replication.md)
- [x] [Sharding](04-databases-and-storage/13-sharding.md)
- [x] [Partitioning](04-databases-and-storage/14-partitioning.md)
- [x] [Database Transactions](04-databases-and-storage/15-database-transactions.md)
- [x] [ACID Properties](04-databases-and-storage/16-acid-properties.md)
- [x] [BASE Properties](04-databases-and-storage/17-base-properties.md)
- [x] [Transaction Isolation Levels](04-databases-and-storage/18-transaction-isolation-levels.md)
- [x] [Dirty Reads, Non-Repeatable Reads and Phantom Reads](04-databases-and-storage/19-read-anomalies.md)
- [x] [Optimistic vs Pessimistic Concurrency](04-databases-and-storage/20-optimistic-and-pessimistic-concurrency.md)
- [x] [Object and Blob Storage](04-databases-and-storage/21-object-and-blob-storage.md)
- [x] [Database connection pooling](04-databases-and-storage/22-database-connection-pooling.md)
- [x] [Query optimization](04-databases-and-storage/23-query-optimization.md)
- [x] [Backup and recovery](04-databases-and-storage/24-backup-and-recovery.md)

## 05 Caching

- [x] [Why caching is required](05-caching/01-why-caching-is-required.md)
- [x] [Client-side caching](05-caching/02-client-side-caching.md)
- [x] [CDN caching](05-caching/03-cdn-caching.md)
- [x] [Application caching](05-caching/04-application-caching.md)
- [x] [Database caching](05-caching/05-database-caching.md)
- [x] [Cache-Aside](05-caching/06-cache-aside.md)
- [x] [Read-Through](05-caching/07-read-through.md)
- [x] [Write-Through](05-caching/08-write-through.md)
- [x] [Write-Around](05-caching/09-write-around.md)
- [x] [Write-Back](05-caching/10-write-back.md)
- [x] [Cache Eviction](05-caching/11-cache-eviction.md)
- [x] [LRU, LFU and FIFO](05-caching/12-lru-lfu-and-fifo.md)
- [x] [Time to Live (TTL)](05-caching/13-time-to-live.md)
- [x] [Cache Invalidation](05-caching/14-cache-invalidation.md)
- [x] [Redis](05-caching/15-redis.md)
- [x] [Memcached](05-caching/16-memcached.md)
- [x] [Distributed Caching](05-caching/17-distributed-caching.md)
- [x] [Cache Stampede](05-caching/18-cache-stampede.md)
- [x] [Cache Penetration](05-caching/19-cache-penetration.md)
- [x] [Cache Avalanche](05-caching/20-cache-avalanche.md)
- [x] [Hot Keys](05-caching/21-hot-keys.md)
- [x] [Cache consistency](05-caching/22-cache-consistency.md)

## 06 Distributed Systems

- [x] [Distributed Systems Fundamentals](06-distributed-systems/01-distributed-systems-fundamentals.md)
- [x] [Strong Consistency](06-distributed-systems/02-strong-consistency.md)
- [x] [Eventual Consistency](06-distributed-systems/03-eventual-consistency.md)
- [x] [Causal Consistency](06-distributed-systems/04-causal-consistency.md)
- [x] [Read-Your-Writes Consistency](06-distributed-systems/05-read-your-writes.md)
- [x] [Quorum](06-distributed-systems/06-quorum.md)
- [x] [Leader Election](06-distributed-systems/07-leader-election.md)
- [x] [Consensus](06-distributed-systems/08-consensus.md)
- [x] [Raft](06-distributed-systems/09-raft.md)
- [x] [Paxos intuition](06-distributed-systems/10-paxos-intuition.md)
- [x] [Distributed Transactions](06-distributed-systems/11-distributed-transactions.md)
- [x] [Two-Phase Commit (2PC)](06-distributed-systems/12-two-phase-commit.md)
- [x] [Saga Pattern](06-distributed-systems/13-saga-pattern.md)
- [x] [Choreography vs Orchestration](06-distributed-systems/14-choreography-vs-orchestration.md)
- [x] [Idempotency](06-distributed-systems/15-idempotency.md)
- [x] [Retries](06-distributed-systems/16-retries.md)
- [x] [Exponential Backoff and Jitter](06-distributed-systems/17-exponential-backoff-and-jitter.md)
- [x] [Deduplication](06-distributed-systems/18-deduplication.md)
- [x] [Distributed Locks](06-distributed-systems/19-distributed-locks.md)
- [x] [Split-Brain Problems](06-distributed-systems/20-split-brain-problems.md)
- [x] [Clock Skew](06-distributed-systems/21-clock-skew.md)
- [x] [Logical Clocks](06-distributed-systems/22-logical-clocks.md)
- [x] [Network Partitions](06-distributed-systems/23-network-partitions.md)
- [x] [Transactional Outbox Pattern](06-distributed-systems/24-transactional-outbox.md)

## 07 Messaging & Async

- [x] [Synchronous vs Asynchronous Communication](07-messaging-and-async/01-synchronous-vs-asynchronous.md)
- [x] [Message Queues](07-messaging-and-async/02-message-queues.md)
- [x] [Publish/Subscribe](07-messaging-and-async/03-publish-subscribe.md)
- [x] [At-Most-Once Delivery](07-messaging-and-async/04-at-most-once-delivery.md)
- [x] [At-Least-Once Delivery](07-messaging-and-async/05-at-least-once-delivery.md)
- [x] [Exactly-Once Semantics and their scope](07-messaging-and-async/06-exactly-once-semantics.md)
- [x] [Apache Kafka](07-messaging-and-async/07-apache-kafka.md)
- [x] [Kafka Topics, Partitions, Brokers and Consumer Groups](07-messaging-and-async/08-kafka-topics-partitions-brokers-and-groups.md)
- [x] [Event Streams](07-messaging-and-async/09-event-streams.md)
- [x] [RabbitMQ](07-messaging-and-async/10-rabbitmq.md)
- [x] [Azure Service Bus](07-messaging-and-async/11-azure-service-bus.md)
- [x] [Azure Event Hubs](07-messaging-and-async/12-azure-event-hubs.md)
- [x] [Backpressure](07-messaging-and-async/13-backpressure.md)
- [x] [Dead Letter Queues](07-messaging-and-async/14-dead-letter-queues.md)
- [x] [Message Ordering](07-messaging-and-async/15-message-ordering.md)
- [x] [Event Replay](07-messaging-and-async/16-event-replay.md)
- [x] [Poison Messages](07-messaging-and-async/17-poison-messages.md)
- [x] [Event-Driven Architecture](07-messaging-and-async/18-event-driven-architecture.md)
- [x] [Message schema evolution](07-messaging-and-async/19-message-schema-evolution.md)
- [x] [Consumer idempotency](07-messaging-and-async/20-consumer-idempotency.md)

## 08 Architecture Patterns

- [x] [Monolithic Architecture](08-architecture-patterns/01-monolithic-architecture.md)
- [x] [Modular Monolith](08-architecture-patterns/02-modular-monolith.md)
- [x] [Microservices Architecture](08-architecture-patterns/03-microservices-architecture.md)
- [x] [Service-Oriented Architecture](08-architecture-patterns/04-service-oriented-architecture.md)
- [x] [Service Discovery](08-architecture-patterns/05-service-discovery.md)
- [x] [Circuit Breaker](08-architecture-patterns/06-circuit-breaker.md)
- [x] [Timeout](08-architecture-patterns/07-timeout.md)
- [x] [Bulkhead](08-architecture-patterns/08-bulkhead.md)
- [x] [Retry Pattern](08-architecture-patterns/09-retry-pattern.md)
- [x] [CQRS](08-architecture-patterns/10-cqrs.md)
- [x] [Event Sourcing](08-architecture-patterns/11-event-sourcing.md)
- [x] [Multi-Region Architecture](08-architecture-patterns/12-multi-region-architecture.md)
- [x] [Active-Active Architecture](08-architecture-patterns/13-active-active-architecture.md)
- [x] [Active-Passive Architecture](08-architecture-patterns/14-active-passive-architecture.md)
- [x] [Clean Architecture](08-architecture-patterns/15-clean-architecture.md)
- [x] [Hexagonal Architecture](08-architecture-patterns/16-hexagonal-architecture.md)
- [x] [Domain-Driven Design fundamentals](08-architecture-patterns/17-domain-driven-design.md)
- [x] [Strangler Fig Pattern](08-architecture-patterns/18-strangler-fig.md)
- [x] [Backend for Frontend](08-architecture-patterns/19-backend-for-frontend.md)
- [x] [Sidecar Pattern](08-architecture-patterns/20-sidecar-pattern.md)
- [x] [Serverless Architecture](08-architecture-patterns/21-serverless-architecture.md)

## 09 Reliability & Production

- [x] [Observability](09-reliability-and-production/01-observability.md)
- [x] [Structured Logging](09-reliability-and-production/02-structured-logging.md)
- [x] [Metrics](09-reliability-and-production/03-metrics.md)
- [x] [Distributed Tracing](09-reliability-and-production/04-distributed-tracing.md)
- [x] [OpenTelemetry](09-reliability-and-production/05-opentelemetry.md)
- [x] [SLIs](09-reliability-and-production/06-slis.md)
- [x] [SLOs](09-reliability-and-production/07-slos.md)
- [x] [SLAs](09-reliability-and-production/08-slas.md)
- [x] [Error Budgets](09-reliability-and-production/09-error-budgets.md)
- [x] [Failure Modes](09-reliability-and-production/10-failure-modes.md)
- [x] [Graceful Degradation](09-reliability-and-production/11-graceful-degradation.md)
- [x] [Fault Tolerance](09-reliability-and-production/12-fault-tolerance.md)
- [x] [Disaster Recovery](09-reliability-and-production/13-disaster-recovery.md)
- [x] [RPO and RTO](09-reliability-and-production/14-rpo-and-rto.md)
- [x] [CI/CD](09-reliability-and-production/15-ci-cd.md)
- [x] [Rolling Deployments](09-reliability-and-production/16-rolling-deployments.md)
- [x] [Blue-Green Deployments](09-reliability-and-production/17-blue-green-deployments.md)
- [x] [Canary Deployments](09-reliability-and-production/18-canary-deployments.md)
- [x] [Rollbacks](09-reliability-and-production/19-rollbacks.md)
- [x] [Feature Flags](09-reliability-and-production/20-feature-flags.md)
- [x] [Security](09-reliability-and-production/21-security.md)
- [x] [Secrets Management](09-reliability-and-production/22-secrets-management.md)
- [x] [Least Privilege](09-reliability-and-production/23-least-privilege.md)
- [x] [Zero Trust fundamentals](09-reliability-and-production/24-zero-trust-fundamentals.md)
- [x] [Incident Management](09-reliability-and-production/25-incident-management.md)
- [x] [Chaos Engineering](09-reliability-and-production/26-chaos-engineering.md)
- [x] [Infrastructure as Code](09-reliability-and-production/27-infrastructure-as-code.md)
- [x] [Cloud Cost Optimization](09-reliability-and-production/28-cloud-cost-optimization.md)

## 10 Classic System Designs

- [ ] URL Shortener
- [ ] Distributed Rate Limiter
- [ ] WhatsApp-like Chat and Messaging System
- [ ] Social Media News Feed
- [ ] Notification System
- [ ] Dropbox-like File Storage System
- [ ] YouTube-like Video Streaming System
- [ ] Search Engine
- [ ] Distributed Web Crawler
- [ ] Uber-like Ride-Hailing System
- [ ] Distributed Payment System

### Supplementary cases

- [ ] E-Commerce Platform
- [ ] Ticket Booking System
- [ ] Online Banking System
- [ ] Distributed Job Scheduler
- [ ] API Gateway
- [ ] Centralized Logging Platform
- [ ] Distributed Cache
- [ ] Feature Flag Management System
- [ ] AI-powered RAG Application
