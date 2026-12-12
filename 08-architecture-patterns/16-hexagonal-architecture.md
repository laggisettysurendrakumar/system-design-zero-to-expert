# Hexagonal Architecture

[Previous lesson](15-clean-architecture.md) · [Module index](README.md) · [Next lesson](17-domain-driven-design.md)

**Before you start.** Understand a function contract and different implementations.

**Learning objective.** Define a booking port that preserves business behavior across adapters.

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

## Decision walkthrough — Receive reservation

A cinema website and a kiosk both call ReserveSeat. The core requests a conditional claim through a storage interface. A test adapter keeps a dictionary while the production adapter uses a transaction. Both must distinguish taken from temporarily unavailable. A timeout leaves uncertainty. A storage adapter that maps every exception to sold out misleads the buyer and hides outages. Run the same contract tests against both implementations before switching.

```mermaid
flowchart TD
  A["Receive reservation"] --> B{"Adapter confirms claim?"}
  B -->|Yes| C["Return confirmed hold"]
  B -->|No| D["Check original operation"]
  D --> E{"Verified existing claim?"}
  E -->|Yes| C
  E -->|No| F["Return precise refusal or pending"]
```

**A second domain.** A parcel service supports two shipping providers. Each adapter translates the provider’s response into accepted, rejected or pending. With two caller types and two providers, one common use case avoids four separately implemented dispatch policies.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def reserve(claim):
    return {True:"held",False:"taken",None:"pending"}[claim("A12")]
print([reserve(lambda seat: result) for result in [True,False,None]])
```

Expected output

```text
['held', 'taken', 'pending']
```

The callable is an output port. Three small adapters supply different results. Lab 01 supplies an HTTP input boundary. Identify where HTTP status mapping belongs without requiring the core to parse HTTP.

## Design tradeoffs and production signals

Use ports when you need to preserve a stable interaction or test against multiple delivery paths. Do not confuse ports with network ports or hexagonal layout with a required six sides. Ports and adapters overlap strongly with Clean Architecture; select vocabulary the team can apply consistently.

## Practice

Where should an HTTP 409 response originate?

<details>
<summary>Worked answer</summary>

The core can report a booking conflict in domain terms. The HTTP adapter maps it to 409. A queue adapter may represent the same result differently while keeping the same business rule.

</details>

## Interview scenario

A new provider cannot tell whether a timeout committed. Should its adapter retry immediately?

<details>
<summary>Worked answer</summary>

Expose uncertainty through the contract. Query by stable identity or escalate reconciliation. Only retry if the remote effect is known to be repeat-safe.

</details>

## What to remember

Define the behavior a port promises, including failure and uncertainty. Test adapters against the same expectations.

## Further reading and practice

[C# lab — rest api](../hands-on-labs/csharp/01-rest-api/README.md)

[Primary reading](https://alistair.cockburn.us/hexagonal-architecture/)
