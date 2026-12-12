# Architecture decision records

## 001: Use the gateway for coarse-grained scope, not for a simulated identity product

**Decision:** A small .NET gateway validates a short-lived signed local JWT, rejects unknown method/route combinations, and routes to known internal services. A read token is never accepted for a write. Internal credentials are generated at deployment time; no key is committed.

**Alternatives:** Trust a caller-supplied user header (cannot establish trust); run a full external identity provider (would require provisioning outside this local lab). Production should use a trusted identity provider plus existing user/tenant checks at the service that owns the data.

**Consequence:** Easy local reproduction, but one synthetic tenant and coarse API scopes do not show tenant isolation.

## 002: One database per service and asynchronous hand-offs

**Decision:** Orders, Inventory and Payments each use a database and account. Keep local changes atomic with an outbox and use idempotent inbox processing. Cache only catalog metadata. Keep one replica per outbox relay until a lease or another coordination strategy exists.

**Alternatives:** One shared database transaction would hide failure recovery across service boundaries. XA-style distributed commit is not implemented; it would add operational coupling and would still not make an external provider transactional.

**Consequence:** The rollback is a compensating business step. A single PostgreSQL server is a local convenience, not infrastructure isolation. A production migration must reason about retries, recovery and distributed ownership.

## 003: Restore PostgreSQL after quiescing application messages

**Decision:** Verify the outbox and broker drain, quiesce the service writers, and do three logical dumps. Restore into a separate Kubernetes namespace and start applications only after database restore. Reset the cache because its data can be reconstructed. Do not assume a backup alone is evidence of recovery.

**Alternatives:** Use live backups independently and assume an atomic snapshot across databases (not sound); include a broker snapshot and resume in-flight workflows (requires a more advanced consistency and replay protocol); use physical continuous archiving (appropriate for a real system, outside this lab).

**Consequence:** The drill has a known cutoff and a measurable recovery path, with one deliberately lost post-cutoff witness. It does not prove recovery under ongoing writes or correlated infrastructure loss.

## 004: Use kind for delivery verification

**Decision:** Build real images and apply the same declarative manifests in CI. Restrict load to the isolated synthetic gateway. Deploy two namespaces to check recovery without changing the source namespace.

**Alternatives:** Publish a public staging environment (unnecessary access and cost); only lint YAML (doesn't show it starts or recovers).

**Consequence:** Classroom and CI runs use the same entry point. There is no registry-based promotion, production TLS, autoscaling, or independent cloud fault domain.
