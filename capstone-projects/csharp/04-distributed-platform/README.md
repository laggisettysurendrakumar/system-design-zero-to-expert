# Capstone 4: Deliver and recover a distributed commerce platform

When a distributed checkout goes offline, fixing the website is only half the work. You also need to know what was paid for, which stock was reserved, and whether it is safe to start accepting orders again. This capstone combines the [commerce services](../03-event-driven-commerce/README.md) with an authenticated .NET gateway, repeatable Kubernetes manifests and a restore drill.

## 1. Run from a clean local checkout

Install Docker, kind, a compatible kubectl, Bash, OpenSSL and Python 3. Allow at least several minutes and enough memory for a local Kubernetes node with two namespaces. From the repo root:

```bash
bash capstone-projects/csharp/04-distributed-platform/check-local.sh
```

This is the same entry point as the GitHub Actions job. It creates one temporary kind cluster, builds and loads local OCI images, and keeps its Kubernetes configuration separate. It publishes no real ingress, uses synthetic data only, and removes its cluster and backup files on exit. Docker image and package downloads are the only external infrastructure needed; the test traffic targets its own services.

Expect PASS lines for gateway authorization, a cross-service trace, outage isolation and recovery, a bounded k6 baseline and an isolated restore. The drill prints the measured time instead of assuming the objectives are met. The wrapper returns nonzero on missed objectives or correctness checks.

## 2. Start at the only public-facing boundary in the exercise

[Program.cs](Program.cs) maps a deliberately short list of API routes. The gateway verifies a signed, time-bounded JWT, including issuer and audience. The test mints short-lived synthetic tokens through a local CLI in the running container. An anonymous request gets 401; a read token trying to create an order gets 403. A write token can submit a synthetic order and then a read token can observe its status. The implementation constructs fresh upstream requests without the bearer token. The live authorization smoke checks 401 and 403; it does not separately exercise expiry, wrong issuer/audience, or the 429 threshold.

Routes use preconfigured service names, no arbitrary destination or redirects, bounded upstream waits, and a shared per-instance rate limit for authorized API calls (not ingress protection for anonymous traffic). It does not retry order writes automatically. When Inventory is scaled to zero, catalog reads fail with 503 while the Orders read still works; after Inventory returns, the catalog works again. Availability is a per-operation property, not a single green health flag.

## 3. Follow one request through the platform

The gateway forwards the Orders request on an internal ClusterIP Service. Orders stores the request in its PostgreSQL database, then ledger and outbox processing coordinate with Inventory and Payments over RabbitMQ. The application caches product names in Redis, not stock or payment decisions. Each service has its own DB account and logical database. The single PostgreSQL server and single kind node are still shared failure domains.

The gateway and backend use the real .NET OpenTelemetry SDK. An incoming HTTP context flows through the downstream request, and the backend carries it in the durable event envelope. The test looks for the same exported trace ID in a gateway client and an Orders consumer span. This is a correlation check, not a full trace backend or an audit of telemetry under load; the readable output is stdout.

## 4. Deploy it from source and test it

[The data services manifest](infra/services.yaml) defines Services, deployments and persistent volumes. [The application manifest](infra/apps.yaml) defines workloads, probes and service names. The harness provides generated local Secrets and the [database initializer](infra/init.sh), applies the manifests, and waits on Kubernetes rollout status and checks a read-only request through the gateway before making a write. Pod readiness can precede the cluster's Service routing updates. Application pods run non-root, drop capabilities, and don't mount a service-account token. The .NET pods use a single replica per role because the outbox worker doesn't implement a distributed relay lease.

The pipeline delivers to an ephemeral kind cluster, not to a public production environment. [The load profile](load.js) makes a short read-only test against the fixed in-cluster gateway path, with two virtual users, an issued test read token and checks for both HTTP success and the expected product. It is a smoke test, not a capacity estimate or an authorization test alone.

## 5. Understand the restore gate

1. Create and confirm a source order for two seats. Stop the gateway, check outboxes and RabbitMQ queues drain, stop all three backend services, wait for their actual pods to disappear and recheck the drain so separate database backups share an application-consistent cutoff in this isolated experiment.
2. Take three real PostgreSQL backups using `pg_dump -Fc`. Resume the source, then create a second order to prove the original system has data newer than the backup. The first order is `durable-1`; the deliberately post-cutoff witness is `after-cutoff`.
3. Build the recovery namespace with fresh broker, cache, credentials and empty target databases. Restore the database files using `pg_restore` before the backend services start. Point the verify step to the recovered gateway; do not modify the source.
4. Assert the first order is confirmed, and compare exact order, stock, hold and payment rows against the source cutoff. The post-cutoff order is intentionally absent from recovery and remains confirmed at the source after the drill. Neither RabbitMQ nor Redis is restored from backup: the queue was drained and the cache is reconstructible.

**RTO objective:** 300 seconds from declaring the simulated outage to passing recovered-service and data checks. **Backup cutoff age objective:** at most 150 seconds before outage declaration; the post-cutoff witness illustrates potential data loss. These are measurements for an already-running single kind cluster with application images built and loaded, not service-level promises or proof of zero loss under live writes. The credentials are rotated for the restored namespace rather than taken from the database backup.

## 6. What production would change

Use production identity with key rotation, per-user or tenant authorization, TLS and enforced network policy. This lab uses one synthetic tenant and does not perform object-level access checks. Kubernetes Secrets are not a substitute for an external secret manager; scoped lab access matters. Use a real remote backup destination and verify encryption, recovery under load, separated failure domains, dependency recovery, versioned migrations and disaster procedures. None of the source checkout, PVC snapshots, broker snapshots or telemetry backend are a substitute for an application recovery plan.

See the [architecture decisions](ADR.md) for alternatives and the [review handoff](../../../IMPLEMENTATION-REVIEW.md) for validation priorities.
