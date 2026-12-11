# Service-Oriented Architecture

[Previous lesson](03-microservices-architecture.md) · [Module index](README.md) · [Next lesson](05-service-discovery.md)

## What it means

**Service-oriented architecture (SOA)** organizes capabilities behind service contracts so different applications can reuse them. In common enterprise usage it often emphasizes organization-wide integration and shared capabilities. It does not require one particular protocol or broker.

## Why it matters

A theater chain might need booking, customer records and billing across web, on-site counters and partners. Stable service contracts avoid every channel building separate rules and integrations.

## Everyday analogy

Several departments use the same accounts office. Reuse can make rules consistent, but if all decisions funnel through one oversized office, it becomes slow to change and a common point of failure.

## Follow a booking request

1. Define an inventory contract for booking websites, box offices and authorized resellers.
2. Establish contract ownership, authentication, rate limits and versioning.
3. Use messaging or direct calls as needed, rather than requiring every interaction to pass through one central transformation layer.
4. Preserve ownership: a shared integration service should not take over critical booking rules from the domain that owns them.

## Worked example

Three channels each integrate separately with four internal services: up to 12 connector relationships if everyone talks to everything. A shared contract can reduce duplicate mappings, but only if it doesn't become an all-knowing mediator with synchronized releases for every team.

## Design tradeoffs and production signals

Use shared services for capabilities genuinely common across systems. Microservices also use service contracts; “SOA versus microservices” is not a strict technical boundary. Compare governance, autonomy, failure isolation and reuse costs. Measure shared bottlenecks and contract-change lead time.

## Practice

Does SOA require an enterprise service bus?

<details>
<summary>Worked answer</summary>

No. A service bus is one integration mechanism. Service orientation is about capabilities and contracts, which can be delivered through APIs, messages or other supported mechanisms.

</details>

[Primary reading](https://www.ibm.com/think/topics/soa)
