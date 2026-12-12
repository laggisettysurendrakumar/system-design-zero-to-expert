# Distributed Payment System

[Previous case](10-ride-hailing-system.md) · [Case index](README.md) · [Next case](12-e-commerce-platform.md)

**Before you start.** Know the difference between an authorization, a capture and an uncertain response.

**Learning objective.** Design a payment attempt that survives a timeout without a second capture.

## What we are building

Design a service that records payment attempts with an outside provider and can explain exactly what happened after delays or retries. It must distinguish authorization, capture, refund, and unknown outcome. This is a hypothetical engineering design, not financial advice or a live integration.

## Scope and promises

Support one currency and provider first. Assume 100 new payment attempts/s at peak, with a service goal to return a provisional response within one second and an operational target to investigate unresolved attempts older than five minutes. A valid response can be pending; success requires evidence.

## Size the first version

If the provider stays slow for five minutes at 100 attempts/s, up to 30,000 attempts can become pending if intake continues. Define a smaller safe ceiling and reject or defer new work deliberately. Track reconciliation worker throughput independently of new authorizations.

## API and stored state

`POST /payments` accepts a stable merchant attempt key, amount in explicitly labeled minor units and currency. `GET /payments/{id}` returns the durable state. Use provider tokens instead of raw card details, store provider references, and retain an auditable transition history.

## Follow the request

1. Create the attempt and bind its idempotency key to immutable request fields.
2. Call the provider with a supported stable key. Record known results and keep timeouts pending rather than asserting failure.
3. Authenticate provider notifications and deduplicate them. Resolve ambiguous order with verified provider state.
4. Append ledger-relevant transitions durably and reconcile regularly against provider and settlement records. Refunds are independent auditable operations.

## Failure and recovery

The provider captured a payment but the response was lost. Reuse the key or query by provider reference; don't create a new charge or tell the buyer the payment failed. If the original result cannot be established, keep it pending and surface it to review. Measure unknown age, reconciliation mismatches, duplicates and authorization versus capture rates.

## High-level design (HLD)

The payment API creates a durable attempt before invoking the provider. A provider adapter submits the stable reference and records verified responses. A reconciliation worker revisits uncertain cases and compares provider evidence with the local history. Only verified transitions trigger downstream booking updates. Keep notification failures outside payment settlement. The design uses synthetic amounts and no live provider calls.

```mermaid
flowchart TD
  A["Merchant checkout"] --> B["Payment API"]
  B --> C["Attempt and transition ledger"]
  B --> D["Provider adapter"]
  D --> E["Provider status and reconciliation"]
  E --> F["Verified outcome events"]
```

## Low-level design (LLD) and data model

Payment(id, merchant, attemptKey, amountMinor, currency, state, providerRef) has a unique merchant and attemptKey pair. Persist a digest of immutable request fields. Reject reuse with a changed amount. Transition(paymentId, sequence, fromState, toState, evidenceId) stores each confirmed change. Serialize transitions with an expected state or version. A delayed authorization response cannot downgrade a capture. A refund is a separate tracked operation tied to the original capture.

## Cinema walkthrough

1. A cinema buyer submits 25,000 minor units for booking B42. The service records attempt X and sends X to the provider.
2. The provider captures funds but the response is late. Return pending within the response target and retain the original reference for reconciliation.
3. A verified status query finds the capture. Confirm only if B42 still owns the seat. If the hold expired, open a separately tracked reversal case and keep the customer informed.

**Compare another domain.** A subscription service uses a separate attempt per billing period. Repeating the same invoice operation must not collect twice. A later month is a distinct obligation even when the price is unchanged.

## Cost model and scaling stages

A five-minute interruption can leave 30,000 unresolved attempts. With 150 status checks per second and 50 new uncertain cases per second, spare capacity is 100 per second. The backlog clears in 300 seconds if each check resolves one case. At an illustrative 0.002 units per status call the initial 30,000 checks alone cost 60 units. Include repeated checks in the operating budget.

1. **Start.** Start with a single provider, explicit pending state and daily evidence reconciliation.
2. **Scale.** Scale workers by oldest pending age and provider capacity. Partition by payment ID while keeping each attempt uniquely constrained.
3. **Recover.** After a provider outage, reconcile old references before initiating replacements. Investigate inconsistent amounts, unknown outcomes and delayed callbacks separately.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
allowed = {"pending":{"authorized","captured","declined"},"authorized":{"captured","voided"},"captured":set()}
state = "pending"
for event in ["captured","authorized","captured"]:
    if event in allowed.get(state,set()):
        state = event
    print(state,end=" ")
```

Expected output

```text
captured captured captured
```

The toy policy accepts direct capture and ignores a late authorization and duplicate capture. Preserve real callback evidence even when a transition is ignored. Lab 15 illustrates recovery when authorization and booking confirmation happen separately.

## Tradeoffs and production signals

Prefer one durable payment state machine over ad hoc flags. Do not hold a database lock across a remote payment call. Keep configurable provider timeouts and data handling boundaries, and test with a fake provider for duplicate callbacks, lost replies and conflicting states.

## Practice

Should a retry with the same idempotency key for the same order automatically allow a larger amount?

<details>
<summary>Worked answer</summary>

No. A reused key should not silently describe a different operation. Reject conflicting parameters; a legitimate changed amount requires an explicit separately tracked action, with the previous attempt resolved.

</details>

## Interview scenario

What if a second payment key arrives for the same order while X is pending?

<details>
<summary>Worked answer</summary>

An attempt key deduplicates only that attempt. Enforce an order-level policy for outstanding payments, resolve the earlier reference and bind successful capture to the order once. Review conflicting evidence before collecting again.

</details>

## What to remember

A payment status is an evidence-backed business fact. A timeout needs investigation, not a fresh charge.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Further reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
