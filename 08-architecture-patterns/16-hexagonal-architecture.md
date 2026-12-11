# Hexagonal Architecture

[Previous lesson](15-clean-architecture.md) · [Module index](README.md) · [Next lesson](17-domain-driven-design.md)

## What it means

**Hexagonal architecture**, also called **ports and adapters**, defines explicit ways to enter or leave an application core. A **port** is an interaction contract. An **adapter** translates between that contract and an outside mechanism such as HTTP, a queue, a database, or a payment provider.

## Why it matters

A booking use case should be usable from a website, admin app or queue without copying the business logic. Outside technology changes should stay at the adapter where possible.

## Everyday analogy

A theater accepts applications through a window or a website, but both forms reach the same reservation rules. The shapes of the counters are not the point; the stable boundary is.

## Follow a booking request

1. Expose a ReserveSeat use case as an input port.
2. Build an HTTP adapter that translates the request, and a batch adapter that supplies the same validated operation contract.
3. Define output ports for persistence or other external needs, and implement them with real adapters.
4. Test both the core contract and real adapters, including authorization, timeout mapping and database constraints.

## Worked example

A CLI and a website both reserve tickets. Duplicating seat rules can make the CLI sell a seat the website rejects. Have both call the same use-case entry while enforcing channel-specific identity and presentation at their respective adapters.

## Design tradeoffs and production signals

Use ports when you need to preserve a stable interaction or test against multiple delivery paths. Do not confuse ports with network ports or hexagonal layout with a required six sides. Ports and adapters overlap strongly with Clean Architecture; select vocabulary the team can apply consistently.

## Practice

Where should an HTTP 409 response originate?

<details>
<summary>Worked answer</summary>

The core can report a booking conflict in domain terms. The HTTP adapter maps it to 409. A queue adapter may represent the same result differently while keeping the same business rule.

</details>

[Primary reading](https://alistair.cockburn.us/hexagonal-architecture/)
