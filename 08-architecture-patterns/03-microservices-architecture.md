# Microservices Architecture

[Previous lesson](02-modular-monolith.md) · [Module index](README.md) · [Next lesson](04-service-oriented-architecture.md)

## What it means

**Microservices** divide a product into services that can be developed and deployed independently. A service usually owns a business capability and the data rules needed for it. Calls and events now cross process and network boundaries.

## Why it matters

Independent releases and failure isolation help when distinct capabilities grow at different rates. They add latency, deployment work, versioned contracts, and uncertainty when requests time out.

## Everyday analogy

Several dedicated shops replace counters in one store. Each chooses its own schedule and staffing. A customer flow spanning two shops needs separate agreements; it cannot assume both counters share the same cash register.

## Follow a booking request

1. Keep the seat-claim invariant inside the Booking service. Catalog owns public listing details.
2. Send a payment authorization request using an idempotency key and track pending versus confirmed outcomes.
3. Publish completed facts for independently deployed reporting and notifications.
4. Set timeouts, access boundaries, trace IDs and compatibility policy before splitting services. Test partial failure, not just happy-path calls.

## Worked example

Seven services on the same synchronous path each add 20 ms of work in a simple sequential example: 140 ms before network overhead. Parallelism only helps independent work. Replace unnecessary inter-service calls with owned data or derived copies where freshness permits.

## Design tradeoffs and production signals

Use when independent deployment, scaling or ownership justify the coordination costs. Keep boundaries around business capabilities rather than creating one service per table. Monitor fan-out, failures by dependency, deployment lead time, and how often “independent” services still need synchronized releases.

## Practice

A new split requires deploying both services for almost every feature. What does this suggest?

<details>
<summary>Worked answer</summary>

The boundary or contract may be poorly chosen. Reconsider data ownership and change patterns; combining the services or improving compatibility can be better than keeping nominal independence.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/microservices)
