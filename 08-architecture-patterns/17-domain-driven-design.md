# Domain-Driven Design fundamentals

[Previous lesson](16-hexagonal-architecture.md) · [Module index](README.md) · [Next lesson](18-strangler-fig.md)

**Before you start.** Know the difference between an entity ID and a status.

**Learning objective.** Translate business language into ownership, rules and explicit state changes.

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

## Decision walkthrough — Request cancellation

At a cinema, canceled can mean a hold expired, a booking was withdrawn or a payment was reversed. Ask support to describe the timeline of one disputed ticket. Record separate booking and settlement states. A canceled booking may coexist with a pending refund. A seat owner must prevent two active claims while the payment owner handles money. Connect them with stable references and explicit events. A support screen can then explain both outcomes without inventing one ambiguous status.

```mermaid
flowchart TD
  A["Request cancellation"] --> B{"Booking eligible?"}
  B -->|Yes| C["Cancel booking and request reversal"]
  B -->|No| D["Check existing cancellation"]
  D --> E{"Still needs cancellation after review?"}
  E -->|Yes| C
  E -->|No| F["Report current state"]
```

**A second domain.** A rental company distinguishes returning a vehicle from settling damage charges. With three rental states and four settlement states, a single combined field can require up to twelve combinations. Separate models make each transition easier to validate.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
allowed = {"held":{"confirmed","expired"},"confirmed":{"cancelled"},"cancelled":set()}
state = "held"
for target in ["confirmed","cancelled","confirmed"]:
    if target in allowed[state]:
        state = target
    print(state,end=" ")
```

Expected output

```text
confirmed cancelled cancelled
```

The final request cannot revive a canceled booking. In Lab 15 trace which transition is a booking decision and which requires another participant. A real API should report invalid transitions explicitly.

## Design tradeoffs and production signals

Use where business language and rules are subtle. A bounded context is not automatically a deployable microservice, and an aggregate is not merely a folder of related records. Track rule duplication, ambiguous names, cross-context changes, and tests from real domain examples.

## Practice

If two contexts both use “customer,” must they reference one shared object containing every attribute?

<details>
<summary>Worked answer</summary>

No. They can use distinct views and a shared identifier or mapping. Share only the information and semantics required by their contract.

</details>

## Interview scenario

Should one aggregate contain every customer, booking and payment?

<details>
<summary>Worked answer</summary>

Group facts that must change consistently in one decision. An oversized aggregate serializes unrelated work. Keep seat ownership local and coordinate payment outcomes separately.

</details>

## What to remember

Use the words operators need during a dispute. Define the rule each owner must preserve.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/microservices/model/domain-analysis)
