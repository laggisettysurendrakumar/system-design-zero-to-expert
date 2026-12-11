# Domain-Driven Design fundamentals

[Previous lesson](16-hexagonal-architecture.md) · [Module index](README.md) · [Next lesson](18-strangler-fig.md)

## What it means

**Domain-driven design (DDD)** models software around the business and its language. A **bounded context** is a boundary within which a term or model has a specific meaning. A **ubiquitous language** is the agreed vocabulary people use in conversation and code inside that context.

## Why it matters

“Reservation” can mean a temporary seat hold to Booking and a confirmed payment commitment to Finance. Agreeing on the exact meaning prevents one team's model from becoming everyone's accidental contract.

## Everyday analogy

A theater uses “hold” to mean a blocked seat, while a bank uses “hold” for funds reserved on a card. Translating between offices prevents the same word from hiding different guarantees.

## Follow a booking request

1. Talk with support, box office and payment owners about an actual booking timeline, including cancellation and disputes.
2. Draw separate contexts for seat ownership and payment authorization with clear definitions and IDs.
3. Put rules that must be consistent together under an explicit write boundary; an **aggregate** is one way DDD groups business state and invariants for coordinated updates.
4. Translate events across contexts rather than sharing one ambiguous model or copying every internal field.

## Worked example

A receipt pipeline treats PaymentAuthorized as equivalent to BookingConfirmed and sends a ticket before the seat is committed. Distinct domain terms and a clear translation contract fix the mistaken assumption. The database design must still enforce each context's invariant.

## Design tradeoffs and production signals

Use where business language and rules are subtle. A bounded context is not automatically a deployable microservice, and an aggregate is not merely a folder of related records. Track rule duplication, ambiguous names, cross-context changes, and tests from real domain examples.

## Practice

If two contexts both use “customer,” must they reference one shared object containing every attribute?

<details>
<summary>Worked answer</summary>

No. They can use distinct views and a shared identifier or mapping. Share only the information and semantics required by their contract.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/model/domain-analysis)
