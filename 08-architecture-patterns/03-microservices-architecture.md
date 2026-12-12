# Microservices Architecture

[Previous lesson](02-modular-monolith.md) · [Module index](README.md) · [Next lesson](04-service-oriented-architecture.md)

**Before you start.** Know how network calls differ from method calls.

**Learning objective.** Choose service boundaries that preserve seat ownership and tolerate remote failure.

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

## Decision walkthrough — Reserve seat

A cinema separates Catalog from Booking. The public page can survive a catalog outage with a recent summary. Booking must still check live inventory. If each of four sequential remote calls consumes 60 ms, the chain spends 240 ms before local work. A 300 ms deadline leaves 60 ms for everything else. Remove calls that repeat stable facts, keep the seat claim local and use a durable event for email. If Catalog recovers later, refresh the summary independently.

```mermaid
flowchart TD
  A["Reserve seat"] --> B{"Inventory owner available?"}
  B -->|Yes| C["Request conditional claim"]
  B -->|No| D["Resolve replacement endpoint"]
  D --> E{"Verified owner reachable?"}
  E -->|Yes| C
  E -->|No| F["Report pending or unavailable"]
```

**A second domain.** A retailer separates stock reservation from product reviews. A missing review score should not stop a sale. A missing stock decision must stop confirmation or leave the order pending.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for calls in [1,4,6]:
    remaining = 300-calls*60
    print(remaining,end=" ")
```

Expected output

```text
240 60 -60
```

Negative time means the sequential design already exceeds budget. Lab 20 runs catalog and booking separately. Identify which failures cross the service boundary and where callers need time limits.

## Design tradeoffs and production signals

Use when independent deployment, scaling or ownership justify the coordination costs. Keep boundaries around business capabilities rather than creating one service per table. Monitor fan-out, failures by dependency, deployment lead time, and how often “independent” services still need synchronized releases.

## Practice

A new split requires deploying both services for almost every feature. What does this suggest?

<details>
<summary>Worked answer</summary>

The boundary or contract may be poorly chosen. Reconsider data ownership and change patterns; combining the services or improving compatibility can be better than keeping nominal independence.

</details>

## Interview scenario

Should every database table become a service?

<details>
<summary>Worked answer</summary>

Start with business decisions that need independent ownership or scaling. Splitting seat state from the rule that protects it may replace one transaction with several fragile calls.

</details>

## What to remember

Independent deployment is valuable when a service can also own a coherent decision.

## Further reading and practice

[C# lab — docker microservices](../hands-on-labs/csharp/20-docker-microservices/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/microservices)
