# Failure Modes

[Previous lesson](09-error-budgets.md) · [Module index](README.md) · [Next lesson](11-graceful-degradation.md)

**Before you start.** Distinguish a failure response from a missing response.

**Learning objective.** Identify slow, missing and incorrect outcomes and choose separate recovery actions.

## What it means

A **failure mode** is a specific way a system can stop meeting a promise. A component can be down, too slow, wrong, overloaded, or reachable only from part of the system.

## Why it matters

A recovery plan for a crash may not cover corruption or a dependency that keeps replying slowly. Naming the mode helps you choose a detector and a response that address the actual problem.

## Everyday analogy

If a box office's light is off, it's obviously closed. A clerk taking ten minutes per customer is a different failure. A fast clerk selling canceled shows is worse in another way.

## Follow a booking request

1. Identify the user promise, like one confirmed claim per seat.
2. List where it can fail: wrong cache record, delayed database write, unavailable region or lost acknowledgement.
3. For each, note what the customer sees, which signal detects it, and the safe default behavior.
4. Exercise selected failures in a bounded test and verify real user outcomes, not merely that components restarted.

## Worked example

A payment provider is slow but never returns an error. A breaker configured only for explicit failure responses may remain closed while queues and deadlines accumulate. Measure latency and timeouts as well as response codes, and consider queue containment.

## Decision walkthrough — Check payment

The cinema sends 60 payment checks per second. At 100 ms per check there are roughly six in flight. If every call slows to three seconds, demand rises to 180 simultaneous checks even if each eventually succeeds. A pool of 60 cannot sustain it. Bound waits, isolate the dependency and separate known declines from unknown outcomes. Reconcile payment references before issuing another charge. Monitor slow successes as well as errors.

```mermaid
flowchart TD
  A["Check payment"] --> B{"Verified outcome within deadline?"}
  B -->|Yes| C["Apply known result"]
  B -->|No| D["Query original payment reference"]
  D --> E{"Outcome recovered?"}
  E -->|Yes| C
  E -->|No| F["Keep pending and escalate"]
```

**A second domain.** A delivery dashboard can receive a prompt but obsolete location. A timeout alarm will miss that failure. Compare the last source timestamp with the accepted freshness limit and display the time of the last verified scan.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for ms in [100,500,3000]:
    print(60*ms//1000,end=" ")
```

Expected output

```text
6 30 180
```

The figures estimate average concurrent work at steady demand without admission limits. In Lab 16 ask whether delayed successes trigger the configured breaker or whether a separate deadline is required.

## Design tradeoffs and production signals

Prioritize by impact, plausibility, detectability and recovery cost. Include shared dependencies and dependencies between failure modes. Avoid assuming redundancy protects against shared credentials, deployments or configuration. Keep evidence and test assumptions against real incidents.

## Practice

A standby passes a health check but lacks access to ticket receipt storage. Which mode did the check miss?

<details>
<summary>Worked answer</summary>

Partial functional failure. The service process can respond while one customer path cannot finish. Add a focused end-to-end check and document dependency-specific actions.

</details>

## Interview scenario

A request returns HTTP success but the wrong seat. Which signal detects it?

<details>
<summary>Worked answer</summary>

Compare the requested show and seat with the committed booking and displayed ticket. Track invariant violations separately from transport failures. Pause affected issuance and reconcile mismatched records.

</details>

## What to remember

Classify failures by the customer promise they break. A fast response can still be incorrect.

## Further reading and practice

[C# lab — polly circuit breaker](../hands-on-labs/csharp/16-polly-circuit-breaker/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/reliability/failure-mode-analysis)
