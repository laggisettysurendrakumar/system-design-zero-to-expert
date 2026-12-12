# Health Checks

[Previous lesson](15-consistent-hashing.md) · [Module index](README.md) · [Next lesson](17-global-traffic-management.md)

**Before you start.** Know how a balancer selects a server.

**Learning objective.** Choose when to withdraw a worker, restart it or let it recover.

## What it means

A **health check** is a test that helps decide whether a service instance should receive traffic. A **liveness** check asks whether the process is functioning well enough to keep running. A **readiness** check asks whether it can accept work right now. External probes and real customer requests can tell different stories.

## Why it matters

A server may be running but unable to make bookings. Routing traffic to it creates preventable errors. On the other hand, treating a brief shared dependency hiccup as proof that every instance must restart can turn a slowdown into an outage.

## Everyday analogy

A restaurant may have its lights on but not be ready to serve because the kitchen is warming up. A greeter can pause new parties without calling an electrician. A green sign is still not proof that each menu item is available.

## Follow a booking request

1. A new booking backend starts, loads configuration, and checks essentials. The readiness check initially fails, so the balancer does not send new holds.
2. After initialization it passes enough probes to be admitted.
3. If traffic becomes unsafe, stop accepting new requests and give current work a bounded time to finish. This is called **draining**.
4. Check actual booking outcomes as well as probe responses. A dependency used only by payments might not be exercised by the booking process's basic check.

## Worked example

Probe every 5 seconds and require three consecutive failures. Ignoring probe duration and reporting lag, a sustained failure is detected roughly 10–15 seconds after onset, depending on where it falls between probes. Faster checks may improve failover time but can amplify load and react to harmless blips.

## When should the cinema reopen a counter?

Imagine a booking worker has finished starting but its local connection pool is stuck. A readiness failure stops new holds. Existing work gets a short chance to finish. If the process still makes progress, let it repair connections. If a local deadlock prevents progress, a separate liveness check can trigger a restart. During initial loading, a startup check gives the worker time to initialize before liveness decisions begin.

Suppose 300 workers each query the same database every five seconds. That adds 60 queries per second on average and possibly 300 at once if synchronized. Spread checks out. A database outage affecting everyone makes restarting every worker especially costly. Keep local progress checks cheap, monitor the dependency separately and return a clear temporary failure for affected writes.

**Parcel warehouse.** A conveyor sensor confirms the belt moves. A second sensor checks whether there is room at the receiving station. A full station should pause incoming parcels. Restarting the belt cannot create space. Require two clear observations before resuming to avoid repeated stops.

```mermaid
flowchart TD
A[Probe worker] --> B{Startup complete?}
B -->|No| C[Wait within startup budget]
B -->|Yes| D{Local progress?}
D -->|Stalled repeatedly| E[Restart worker]
D -->|Yes| F{Ready for holds?}
F -->|No| G[Drain new traffic away]
F -->|Yes| H[Admit after recovery threshold]
```

## Experiment — Trace consecutive probe results

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
ready = True
good = bad = 0
for i, result in enumerate("FFPFFFPFPP", 1):
    good = good + 1 if result == "P" else 0
    bad = bad + 1 if result == "F" else 0
    if bad >= 3:
        ready = False
    if good >= 2:
        ready = True
    print(i * 5, int(ready))
```

Expected output

```text
5 1
10 1
15 1
20 1
25 1
30 0
35 0
40 0
45 0
50 1
```

One means eligible. The pass at second 15 breaks the first failure streak. The failure at 40 interrupts recovery. This model changes routing only. It never restarts the process. Lowering the recovery threshold to one would reintroduce the worker at 35 seconds.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Find the check after B stops. Explain what the successful request to A proves and what timestamps you would need to measure withdrawal time.

## Design tradeoffs and production signals

Use startup, readiness, and liveness policies that match their actions. Don't let a shared transient dependency trigger restart loops. A readiness check can consider essential dependencies when it truly means the instance cannot serve, but plan for the case where every target reports unhealthy. Compare changes in probe state with error rate, queue depth, and end-to-end synthetic checks. Decide whether the balancer rejects traffic or falls back when no healthy targets remain; providers differ.

## Practice

Every backend is restarted because the common database has a five-second latency spike. What was likely wrong with the check?

<details>
<summary>Worked answer</summary>

A restart signal was tied to a shared downstream condition the restart cannot fix. Use a narrow liveness check, and handle the dependency with readiness, deadlines, load shedding, or a degraded mode according to what the service can still do.

</details>

## Interview scenarios

1. At 40 requests per second to a failed target, how many attempts are exposed during detection?
2. Probes pass while every checkout fails. What do you add?

<details>
<summary>Worked answers</summary>

1. For 10 to 15 seconds, about 400 to 600 attempts may reach it before withdrawal. This assumes constant assignment and no earlier passive detection.
2. Measure checkout outcomes and run an isolated synthetic journey with test inventory. Compare its failing step with the probe coverage before expanding checks on every worker.

</details>

## Key takeaways

Each check should trigger a specific corrective action. Measure both withdrawal and recovery against customer outcomes.

## References

[Primary reading](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
