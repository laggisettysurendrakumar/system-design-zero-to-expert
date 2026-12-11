# Health Checks

[Previous lesson](15-consistent-hashing.md) · [Module index](README.md) · [Next lesson](17-global-traffic-management.md)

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

## Design tradeoffs and production signals

Use startup, readiness, and liveness policies that match their actions. Don't let a shared transient dependency trigger restart loops. A readiness check can consider essential dependencies when it truly means the instance cannot serve, but plan for the case where every target reports unhealthy. Compare changes in probe state with error rate, queue depth, and end-to-end synthetic checks. Decide whether the balancer rejects traffic or falls back when no healthy targets remain; providers differ.

## Practice

Every backend is restarted because the common database has a five-second latency spike. What was likely wrong with the check?

<details>
<summary>Worked answer</summary>

A restart signal was tied to a shared downstream condition the restart cannot fix. Use a narrow liveness check, and handle the dependency with readiness, deadlines, load shedding, or a degraded mode according to what the service can still do.

</details>

[Primary reading](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
