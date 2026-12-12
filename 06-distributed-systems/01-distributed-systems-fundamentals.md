# Distributed Systems Fundamentals

[Module index](README.md) · [Next lesson](02-strong-consistency.md)

**Before you start.** Know what a request, response and database commit mean.

**Learning objective.** Distinguish a failed operation from an unknown outcome when messages are delayed.

## What it means

A **distributed system** uses several computers that exchange messages to provide one service. Each computer has its own state and view of events. A **partial failure** means one component or connection can fail while the rest remains alive.

## Why it matters

Spreading work across computers can improve capacity and reliability, but creates uncertainty. A client timeout tells you that a reply did not arrive, not whether a remote side effect happened.

## Everyday analogy

Two box offices share ticket information by phone. If a call drops, the caller cannot tell whether the other office never heard, finished the task, or is still working. Unlike people on a call, computers can use stable operation identifiers and durable records to resolve the uncertainty.

## Follow a booking request

1. The app sends a seat-hold request and a unique attempt ID to the booking service.
2. The service commits the hold, but a network interruption blocks the reply.
3. The app receives a timeout and asks for the outcome of the same attempt. It does not begin a new purchase.
4. The booking service reads the durable outcome and returns the already recorded hold or a truthful pending response.

## Worked example

If the visible request deadline is 500 ms and the database commits at 450 ms, a reply delayed by 100 ms misses the deadline. The server's result and the buyer's observation disagree temporarily, even though both components followed their rules. Use a consistent operation identity and outcome lookup to close that gap.

## Decision walkthrough — Checkout response missing

The cinema app times out after 500 ms. The seat was committed at 450 ms and the reply arrives at 550 ms. The buyer sees a timeout 50 ms before confirmation would arrive. The same timeout could also mean the request never reached the cinema. Keep the attempt ID on the device, look up that operation and repeat only under the same identity. Save the outcome with the seat claim so a crash cannot erase the connection between them.

```mermaid
flowchart TD
  A["Checkout response missing"] --> B{"Outcome recorded?"}
  B -->|Yes| C["Return stored result"]
  B -->|No| D["Reconcile original attempt"]
  D --> E{"Outcome now known?"}
  E -->|Yes| C
  E -->|No| F["Display pending status"]
```

**A second domain.** A parcel terminal sends a print job, then disconnects. The printer may already have produced a label. A job ledger and a scan of the package help decide whether to reprint. A second network request alone cannot reveal what happened physically.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
outcomes = {}
for attempt,delay in [("X",100),("X",20),("Y",10)]:
    outcomes.setdefault(attempt,len(outcomes)+1)
    print("timeout" if 450+delay>500 else outcomes[attempt],end=" ")
```

Expected output

```text
timeout 1 2
```

The first result survives its missing response. The second call finds result 1. This model stores operation outcomes only. The cinema must also enforce seat uniqueness. Lab 13 demonstrates duplicate processing on the consumer side.

## Design tradeoffs and production signals

Keep distribution where it earns its complexity through scale, ownership, or fault isolation. Design deadlines, ownership and error semantics before adding machines. Measure full request traces, dependency deadlines, retries and availability by region. Test with delayed and lost messages rather than only clean crashes.

## Practice

A client times out after asking another service to charge a card. What outcome can the client safely infer?

<details>
<summary>Worked answer</summary>

Only that it did not receive a usable response in time. It cannot infer success or failure. Check by the original idempotency key or transaction reference before initiating another charge.

</details>

## Interview scenario

If three layers each make up to three attempts, how many database calls can one request generate?

<details>
<summary>Worked answer</summary>

In the worst nested case 3 × 3 × 3 gives 27 attempts. Put retry responsibility at a deliberate layer, propagate the deadline and cap total work.

</details>

## What to remember

A timeout describes the caller’s knowledge. Recover the business outcome using stable operation identity.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://www.allthingsdistributed.com/files/amazon-dynamo-sosp2007.pdf)
