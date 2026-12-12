# Service-Oriented Architecture

[Previous lesson](03-microservices-architecture.md) · [Module index](README.md) · [Next lesson](05-service-discovery.md)

**Before you start.** Understand that multiple applications can call one API.

**Learning objective.** Define a reusable business contract across several channels.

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

## Decision walkthrough — Receive partner request

A cinema website, kiosk and reseller all reserve the same seats. The inventory service accepts a show ID, seat list and caller-scoped attempt ID. It returns a hold ID and expiry or a specific rejection. A reseller can change its UI without changing the shared seat rule. With three channels and four independent inventory providers, direct integrations can require twelve mappings. One common contract can reduce this to three callers plus four provider adapters if their promises really align.

```mermaid
flowchart TD
  A["Receive partner request"] --> B{"Supported contract?"}
  B -->|Yes| C["Invoke inventory operation"]
  B -->|No| D["Translate older schema"]
  D --> E{"Meaning preserved?"}
  E -->|Yes| C
  E -->|No| F["Reject unsupported request"]
```

**A second domain.** A university exposes enrollment checks to the library and housing office. Both can reuse the same status contract. The housing office still owns its room allocation rules. A central integration service should not absorb unrelated decisions.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
channels,providers = 3,4
print(channels*providers,channels+providers)
```

Expected output

```text
12 7
```

The arithmetic counts interface mappings, not servers or guaranteed engineering savings. Lab 01 supplies an HTTP contract. Write down which response fields a kiosk must retain across a timeout.

## Design tradeoffs and production signals

Use shared services for capabilities genuinely common across systems. Microservices also use service contracts; “SOA versus microservices” is not a strict technical boundary. Compare governance, autonomy, failure isolation and reuse costs. Measure shared bottlenecks and contract-change lead time.

## Practice

Does SOA require an enterprise service bus?

<details>
<summary>Worked answer</summary>

No. A service bus is one integration mechanism. Service orientation is about capabilities and contracts, which can be delivered through APIs, messages or other supported mechanisms.

</details>

## Interview scenario

One provider supplies a seat estimate instead of a guaranteed hold. Can an adapter return success?

<details>
<summary>Worked answer</summary>

No. Model that weaker result explicitly or exclude the provider from confirmed booking. An adapter can translate fields but cannot create a stronger business guarantee.

</details>

## What to remember

Reuse stable business capabilities and make incompatible guarantees visible to callers.

## Further reading and practice

[C# lab — rest api](../hands-on-labs/csharp/01-rest-api/README.md)

[Primary reading](https://www.ibm.com/think/topics/soa)
