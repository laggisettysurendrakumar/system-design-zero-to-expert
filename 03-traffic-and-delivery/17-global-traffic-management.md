# Global Traffic Management

[Previous lesson](16-health-checks.md) · [Module index](README.md)

## What it means

**Global traffic management** sends a customer to an appropriate region or edge entry point rather than choosing only a server within one site. A region is a separate deployment location. Routing can consider measured latency, health, capacity, or where data is allowed to be processed.

## Why it matters

People far from a single region may wait longer, and a regional outage can make the service unavailable everywhere. Multiple regions can help, but traffic routing does not replicate data or decide which region may safely confirm a booking.

## Everyday analogy

An airline routes callers to a nearby support center and switches to another center if one closes. The second center still needs access to the booking records and enough staff. Sending callers there does not answer which center is authorized to change a record.

## Follow a booking request

1. An Indian customer opens the service. A global entry point chooses a healthy region under the configured policy; a regional balancer then chooses a backend.
2. Reads for a seat map may come from local cache or a replica, where slightly stale results can be acceptable if labeled or reconciled.
3. The reservation write goes only to an authorized writer for the event. If the primary region fails, promote a new writer only after preventing the old writer from accepting conflicting writes.
4. Resume writes after confirming data readiness. If this cannot be done safely, keep browsing available while temporarily disabling reservations.

## Worked example

A DNS-based router stops returning region A after detecting a failure. A resolver that cached A just before the change might continue directing new connections there until the record's time to live expires. Existing connections can outlast DNS changes. A global HTTP proxy can often change which origin gets new requests without waiting for client DNS caches, but it still cannot move an in-flight booking safely by itself.

## Design tradeoffs and production signals

Choose DNS-based routing when directing connections to regional endpoints is sufficient. Choose a global HTTP entry point when per-request routing and HTTP-level visibility are needed. Budget spare regional capacity, test real failover and failback, and measure recovery time and data loss tolerance. Report latency and success by region, data replication lag, and where writes actually committed. Treat residency and correctness as constraints, not preferences.

## Practice

Region B is healthy but its seat database is 15 seconds behind region A. A fails. Can B immediately sell every seat it shows as free?

<details>
<summary>Worked answer</summary>

No. Recent holds may not have reached B. Confirm replication and writer ownership, or apply the explicit recovery policy for uncertain seats. A health signal tells you a region responds, not that its booking state is safe.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/traffic-manager-application-gateway)
