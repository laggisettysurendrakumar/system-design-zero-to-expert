# Choreography vs Orchestration

[Previous lesson](13-saga-pattern.md) · [Module index](README.md) · [Next lesson](15-idempotency.md)

**Before you start.** Recognize an event describing a fact and a command requesting work.

**Learning objective.** Decide which component owns deadlines and compensating actions.

## What it means

**Choreography** coordinates participating services through events they publish and consume without a central workflow controller directing each step. **Orchestration** uses a workflow controller with explicit state and responsibility for deciding what happens next. They can coexist within one system.

## Why it matters

Both patterns can handle a booking workflow, but debugging, change ownership and recovery look different. A workflow with complex branching and deadlines benefits from an explicit view of its current state.

## Everyday analogy

Musicians can follow shared cues, or a conductor can direct transitions. Neither approach makes timing errors impossible. In a system, cues can be duplicated or arrive late, and a conductor needs durable state to resume after a failure.

## Follow a booking request

1. In choreography, a seat-held event causes a payment service to authorize; payment result events let booking complete or decline.
2. In orchestration, a workflow holds state such as seat-held, payment-pending, and confirmed; it asks services to perform each action.
3. Either way, carry one correlation ID and enforce idempotent actions. Do not assume messages are delivered in precisely the intended order.
4. Decide who owns compensation and timeouts. Publish business events for independent consumers such as email and analytics without making them block confirmation unnecessarily.

## Worked example

A workflow adds fraud review, a ten-minute hold expiry and a compensation path after authorization. With many independent handlers, it can be hard to answer who owns the deadline. An orchestrator makes that ownership visible, though the controller now needs careful availability and recovery. Keep notification handling decoupled from its critical path.

## Decision walkthrough — Receive approval

The cinema can publish BookingConfirmed for email, analytics and loyalty points. These independent reactions do not need to block ticket issuance. Payment review is different. One component needs to compare authorization time with the ten-minute hold expiry. Give the workflow controller durable state and a timer. If it restarts at minute twelve, reload the deadline before acting on queued approvals. Separate the critical path from notifications so email outages do not cancel paid tickets.

```mermaid
flowchart TD
  A["Receive approval"] --> B{"Hold valid and review complete?"}
  B -->|Yes| C["Issue confirmation"]
  B -->|No| D["Reload durable workflow"]
  D --> E{"Still eligible after review?"}
  E -->|Yes| C
  E -->|No| F["Run expiry policy"]
```

**A second domain.** A university coordinates admission, document checks and fee deadlines centrally. Clubs can independently subscribe to enrollment announcements. Adding a club should not require changing the admission decision.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
deadline = 600
events = [("review",480),("approval",610)]
done = set()
for name,t in events:
    done.add(name)
    if len(done)==2:
        print("issue" if t<deadline else "expired")
```

Expected output

```text
expired
```

The approval arrives ten seconds too late. Change 610 to 590 to reach issuance. The model assumes ordered processing. Lab 15 helps identify where a real controller should persist decisions and reject duplicate messages.

## Design tradeoffs and production signals

Start with choreography for a small number of loosely related reactions; consider orchestration for a complex lifecycle with audit and timed transitions. Avoid hidden cyclic triggers and sprawling central business logic. Track end-to-end state latency, attempts and duplicate event effects with a shared trace.

## Practice

Must using an orchestrator eliminate all events between services?

<details>
<summary>Worked answer</summary>

No. The workflow can direct state changes while emitting completed business events for independently managed consumers. The distinction is who decides the next critical step.

</details>

## Interview scenario

What if the controller fails after publishing a command?

<details>
<summary>Worked answer</summary>

Store command intent with the workflow transition and use a stable command ID. A recovering relay can resend it while the receiver suppresses duplicate effects.

</details>

## What to remember

Assign each deadline to a named owner. Keep independent reactions outside the mandatory workflow.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/reference-architectures/saga/saga)
