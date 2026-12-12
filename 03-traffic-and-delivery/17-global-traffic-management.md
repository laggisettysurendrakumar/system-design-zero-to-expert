# Global Traffic Management

[Previous lesson](16-health-checks.md) · [Module index](README.md)

**Before you start.** Recall that DNS answers can be cached and replicas can lag.

**Learning objective.** Calculate spare regional capacity and decide when a backup can accept bookings.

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

## Can region B absorb a premiere?

A serves 700 requests per second and B serves 300. B has been tested to 800 at the target latency. Moving everything to B would exceed its capacity by 200 per second. If 250 requests per second are optional recommendations, disabling them leaves 750 and only 50 spare. Test the surviving mix because checkouts may cost more than recommendations.

At the cinema, a buyer submitted a hold to A just before the outage. B may have the latest poster but lack the final hold record. Block conflicting writes until the old writer cannot commit and the new writer has the required history. Look up the original operation key before retrying. If the history is incomplete, mark the outcome unresolved and reconcile it before releasing inventory.

**Exam results.** A second region can serve a previously published results snapshot labeled with its publication time. Grade corrections need a single authoritative version. Keep corrections paused during uncertainty and compare versions before restoring the edit route. This separates the cost of stale reads from the cost of losing an edit.

```mermaid
flowchart TD
A[Region A unavailable] --> B{B has capacity?}
B -->|No| C[Shed optional requests]
C --> D{Request type?}
B -->|Yes| D
D -->|Public read| E[Serve approved snapshot]
D -->|Hold| F{Old writer blocked and history ready?}
F -->|No| G[Pause holds]
F -->|Yes| H[Check original operation key]
```

## Experiment — Separate routing time from write recovery

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
for t in [0, 10, 25, 40, 60]:
    routed = t >= 10
    fenced = t >= 25
    caught_up = t >= 40
    cached_a = t < 60
    print(t, routed, routed and fenced and caught_up, cached_a)
```

Expected output

```text
0 False False True
10 True False True
25 True False True
40 True True True
60 True True False
```

Read the columns as seconds, fresh lookups selecting B, B permitted to write and one resolver retaining A. At second 40 both routing answers coexist. The old endpoint must still refuse writes. These times are illustrative and do not predict actual DNS behavior.

**[C# lab](../hands-on-labs/csharp/10-postgres-replication/README.md)** — Trace a write and its visibility on the replica. Identify the evidence for data freshness and explain why it cannot establish exclusive writer ownership.

## Design tradeoffs and production signals

Choose DNS-based routing when directing connections to regional endpoints is sufficient. Choose a global HTTP entry point when per-request routing and HTTP-level visibility are needed. Budget spare regional capacity, test real failover and failback, and measure recovery time and data loss tolerance. Report latency and success by region, data replication lag, and where writes actually committed. Treat residency and correctness as constraints, not preferences.

## Practice

Region B is healthy but its seat database is 15 seconds behind region A. A fails. Can B immediately sell every seat it shows as free?

<details>
<summary>Worked answer</summary>

No. Recent holds may not have reached B. Confirm replication and writer ownership, or apply the explicit recovery policy for uncertain seats. A health signal tells you a region responds, not that its booking state is safe.

</details>

## Interview scenarios

1. What if only 100 optional requests per second can be removed?
2. How would you move back to A?

<details>
<summary>Worked answers</summary>

1. Demand remains 900 against 800 capacity. Limit another 100 per second at minimum or find capacity before shifting all traffic.
2. Restore A as a follower, verify synchronization and shift a small share of reads. If ownership must move, stop B writes, verify final replication and transfer authority before enabling A.

</details>

## Key takeaways

Regional recovery has separate milestones for capacity, client routing and safe writes. Test each independently.

## References

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/high-availability/traffic-manager-application-gateway)
