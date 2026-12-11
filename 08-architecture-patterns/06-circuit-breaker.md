# Circuit Breaker

[Previous lesson](05-service-discovery.md) · [Module index](README.md) · [Next lesson](07-timeout.md)

## What it means

A **circuit breaker** temporarily stops calling a dependency that appears unhealthy. A common model has **closed** (normal calls), **open** (fail or use fallback immediately), and **half-open** (allow limited trial calls to check recovery).

## Why it matters

Waiting for a dependency that is already failing can consume application workers and harm unrelated features. A breaker limits repeated costly calls; it does not repair the dependency or guarantee that no previous request succeeded.

## Everyday analogy

If the ticket printer keeps jamming, the clerk stops sending pages, tries a test page later, and restores printing if it works. A failed printer check should not stop unrelated ticket searches that do not need the machine.

## Follow a booking request

1. Give a recommendations service its own deadline and circuit breaker.
2. Count qualifying evidence, such as repeated timeouts or server errors, within a policy window.
3. On open, skip recommendations while still returning the booking screen. For payments, do not invent approval as a fallback.
4. After the cool-off period let a small number of probes through; use observed results to reopen or close.

## Worked example

At 100 calls/s with a two-second timeout, a failing dependency can accumulate around 200 in-flight calls under a steady approximation before timeouts clear them. Failing quickly after the breaker opens frees much of that load, but only a correct per-dependency boundary protects unaffected operations.

## Design tradeoffs and production signals

Tune by failure scope, minimum sample size and recovery behavior. Keep expected business rejections out of platform-failure counts unless relevant. Monitor state changes, rejected calls, probe results and degraded feature success. Use a timeout for the individual call and a bulkhead where capacity isolation is also needed.

## Practice

If a payment timed out and the breaker opens, can the app assume that payment did not happen?

<details>
<summary>Worked answer</summary>

No. The breaker only controls future attempts. Reconcile the previous attempt using its stable ID or the payment provider's authoritative status.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/circuit-breaker)
