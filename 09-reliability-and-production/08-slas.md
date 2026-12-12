# SLAs

[Previous lesson](07-slos.md) · [Module index](README.md) · [Next lesson](09-error-budgets.md)

**Before you start.** Distinguish an internal service objective from an external agreement.

**Learning objective.** Compare measurements with different scopes without treating them as interchangeable.

## What it means

A **service level agreement (SLA)** is an external commitment defining covered service targets and, often, remedies or terms if they are missed. An internal **SLO** is a management target; the two may use different definitions and windows.

## Why it matters

Teams must not promise a customer a contract they cannot measure or support. Dependencies with their own targets may not even cover the same operation that a customer uses.

## Everyday analogy

A theater may aim internally to seat most customers promptly, while a rental agreement specifies covered delays and compensation. The agreement has precise scope and terms beyond the operational target.

## Follow a booking request

1. Identify what the actual customer agreement covers, such as an API, tenant or region.
2. Measure that exact scope and window rather than substituting a more favorable internal metric.
3. Set a stronger internal target with a safety margin if feasible.
4. During a breach, preserve evidence and follow the appropriate contractual and support process.

## Worked example

An internal checkout indicator counts correct results within 800 ms. A provider's SLA only covers availability of a public API by a different method. Even if the provider met its SLA, the checkout could miss its internal objective because of dependency latency.

## Decision walkthrough — Review availability report

In a hypothetical cinema agreement the API must respond successfully to 99.5% of eligible monthly calls. Internally the team wants 99.9% correct responses within 800 ms. Out of 100,000 calls, 300 fail and a further 400 are correct but late. Under these illustrative definitions the API delivers 99.7% successful calls but only 99.3% correct and timely calls. Preserve both reports. The internal miss warrants action even though the example agreement threshold was met.

```mermaid
flowchart TD
  A["Review availability report"] --> B{"Scope and counting rules aligned?"}
  B -->|Yes| C["Compare with stated threshold"]
  B -->|No| D["Recalculate eligible population"]
  D --> E{"Equivalent measure available?"}
  E -->|Yes| C
  E -->|No| F["Report separately with limitations"]
```

**A second domain.** A logistics vendor measures parcel acceptance while a retailer promises doorstep arrival. Evidence that every parcel entered the network does not establish on-time delivery. Trace the complete journey and identify where responsibility changes.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
total,failed,late = 100000,300,400
for bad in [failed,failed+late]:
    print(round(100*(total-bad)/total,2),end=" ")
```

Expected output

```text
99.7 99.3
```

The late category excludes failures, so no request is counted twice. Lab 19 helps explain where latency accumulated. These invented thresholds do not describe a real provider’s terms.

## Design tradeoffs and production signals

Use precise definitions and have appropriate owners review enforceable commitments. Track external and internal measurements separately. Avoid multiplying published percentages without considering common failure domains and how the definitions combine.

## Practice

If checkout misses its internal SLO, does it automatically owe customers SLA credits?

<details>
<summary>Worked answer</summary>

No. That depends on the actual agreement's scope, measurement, thresholds and terms. Investigate customer impact without conflating the two measures.

</details>

## Interview scenario

A dashboard reports an outage. Can you infer a service credit from that graph?

<details>
<summary>Worked answer</summary>

Check the actual agreement’s service boundary, reporting window, eligible requests and remedy process. Preserve evidence and keep user recovery moving independently of that review.

</details>

## What to remember

Match the calculation to the promise. Report internal user impact even when an external measure passes.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://sre.google/sre-book/service-level-objectives/)
