# Distributed Transactions

[Previous lesson](10-paxos-intuition.md) · [Module index](README.md) · [Next lesson](12-two-phase-commit.md)

**Before you start.** Understand local commit and rollback.

**Learning objective.** Define which cross-service outcomes require recovery after payment uncertainty.

## What it means

A **distributed transaction** coordinates related changes across more than one independently managed resource, such as databases or services. The phrase can refer to protocols that make one atomic commit decision; workflows that reach a business outcome through several local transactions are a different design.

## Why it matters

A booking might need both a seat reservation and a payment. If one side succeeds and the other fails, the customer needs a truthful status and a way to resolve it. The hard part is choosing which temporary or final outcomes your product can accept.

## Everyday analogy

Buying a bundled journey from two offices can require both legs to be arranged. Having both offices prepare a reservation and jointly commit is different from booking one leg and refunding it if the other fails.

## Follow a booking request

1. List every durable action: seat hold, payment authorization, booking confirmation and receipt.
2. Mark precisely which tools share one database transaction and which are independent. An outside payment provider rarely joins your database transaction.
3. Choose atomic coordination only where all participants support it and its blocking and recovery costs fit. Otherwise model pending states, timeouts, retries and business compensation.
4. Preserve an operation ID across systems and provide a status lookup. On uncertain outcomes, reconcile against both authoritative records.

## Worked example

A provider authorizes payment and its reply is lost. Reversing the seat immediately could release a legitimately pending booking; blindly retrying with a new payment identity could charge twice. Keep the workflow pending, query by the original operation ID, and finalize or compensate only after determining the provider's actual state.

## Decision walkthrough — Resolve paid booking

The cinema holds A12 for ten minutes. At minute eight a payment provider stops responding. There are two minutes left to discover whether the authorization exists. Record the payment attempt ID before calling the provider. If status remains unknown when the hold expires, release inventory according to policy while preserving the unresolved payment case. A later approval must trigger review or a reversal if the seat has been reassigned. Never use an old payment success to displace another buyer.

```mermaid
flowchart TD
  A["Resolve paid booking"] --> B{"Payment and live hold verified?"}
  B -->|Yes| C["Finalize conditionally"]
  B -->|No| D["Query original payment"]
  D --> E{"Both conditions now verified?"}
  E -->|Yes| C
  E -->|No| F["Keep unresolved or compensate"]
```

**A second domain.** A travel package needs a hotel and a train ticket. The hotel may offer free cancellation while the train charges a fee. Reserve the more reversible resource first and state who pays if the second reservation fails.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for paid,live in [(None,True),(True,True),(True,False),(False,True)]:
    action = "pending" if paid is None else "release" if not paid else "confirm" if live else "reverse"
    print(action,end=" ")
```

Expected output

```text
pending confirm reverse release
```

The result names the next action. A reversal remains pending until acknowledged. Lab 15 lets you trace the difference between choosing a recovery step and completing it.

## Design tradeoffs and production signals

Prefer one clear ownership boundary when data naturally belongs together. Across boundaries, compare tolerated inconsistency, lock duration, recovery steps and what's reversible. Monitor stranded states, reconciliation age, and user-visible ambiguity. A sequence of successful HTTP calls is not a shared atomic transaction.

## Practice

Does wrapping the booking service's HTTP call to a provider inside a SQL transaction cause SQL rollback to undo the provider's result?

<details>
<summary>Worked answer</summary>

No. The provider's action is outside that local resource. Record and reconcile the actions, and use an explicit reversal or refund workflow when one is available.

</details>

## Interview scenario

Why not hold a SQL transaction open until the payment API returns?

<details>
<summary>Worked answer</summary>

The external provider cannot be rolled back by that SQL connection. Waiting also consumes locks and pool slots. Persist a short-lived hold and coordinate durable workflow steps instead.

</details>

## What to remember

Make irreversible boundaries visible and give every uncertain action an identity and an owner.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
