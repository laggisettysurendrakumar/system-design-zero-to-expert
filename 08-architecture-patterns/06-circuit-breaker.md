# Circuit Breaker

[Previous lesson](05-service-discovery.md) · [Module index](README.md) · [Next lesson](07-timeout.md)

**Before you start.** Know what a dependency timeout looks like.

**Learning objective.** Trace a circuit breaker through open, probe and recovery states.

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

## Decision walkthrough — Request optional suggestions

The cinema gives recommendations their own circuit. In a teaching policy, three consecutive failures open it for 30 seconds. At 80 incoming requests per second that can avoid roughly 2,400 calls during the break. Return the show page without recommendations. After the delay, permit a small number of trial calls. Close only after the configured evidence of recovery. Multiple instances may probe together, so stagger recovery and monitor the combined probe volume.

```mermaid
flowchart TD
  A["Request optional suggestions"] --> B{"Circuit closed?"}
  B -->|Yes| C["Send bounded request"]
  B -->|No| D["Inspect recovery timer"]
  D --> E{"Probe permitted?"}
  E -->|Yes| C
  E -->|No| F["Return page without suggestions"]
```

**A second domain.** An online store can omit product ratings during a review-service outage. Do not use a working ratings response as evidence that the payment provider has recovered. Separate unrelated failure domains.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
until = 0
failures = 0
for t in [0,1,2,10,32]:
    if t<until:
        print("skip",end=" ")
        continue
    failures += 1
    if failures==3:
        until = t+30
    print("probe" if t==32 else "fail",end=" ")
```

Expected output

```text
fail fail fail skip probe
```

The trace stops at admission of the trial call. Lab 16 runs an actual Polly breaker and shows its recovery behavior. A real policy may use a measured failure ratio instead of consecutive failures.

## Design tradeoffs and production signals

Tune by failure scope, minimum sample size and recovery behavior. Keep expected business rejections out of platform-failure counts unless relevant. Monitor state changes, rejected calls, probe results and degraded feature success. Use a timeout for the individual call and a bulkhead where capacity isolation is also needed.

## Practice

If a payment timed out and the breaker opens, can the app assume that payment did not happen?

<details>
<summary>Worked answer</summary>

No. The breaker only controls future attempts. Reconcile the previous attempt using its stable ID or the payment provider's authoritative status.

</details>

## Interview scenario

Should a sold-out seat count as a circuit failure?

<details>
<summary>Worked answer</summary>

A valid refusal shows the inventory service is responding. Count relevant transport or service failures. Mixing business rejections into the threshold could disable healthy checkout during a popular sale.

</details>

## What to remember

A breaker limits calls during failure. Pair it with a deadline and an explicit fallback.

## Further reading and practice

[C# lab — polly circuit breaker](../hands-on-labs/csharp/16-polly-circuit-breaker/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/circuit-breaker)
