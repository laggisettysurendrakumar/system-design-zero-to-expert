# Distributed Payment System

[Previous case](10-ride-hailing-system.md) · [Case index](README.md) · [Next case](12-e-commerce-platform.md)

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

## Tradeoffs and production signals

Prefer one durable payment state machine over ad hoc flags. Do not hold a database lock across a remote payment call. Keep configurable provider timeouts and data handling boundaries, and test with a fake provider for duplicate callbacks, lost replies and conflicting states.

## Practice

Should a retry with the same idempotency key for the same order automatically allow a larger amount?

<details>
<summary>Worked answer</summary>

No. A reused key should not silently describe a different operation. Reject conflicting parameters; a legitimate changed amount requires an explicit separately tracked action, with the previous attempt resolved.

</details>

[Further reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
