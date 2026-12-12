# Structured Logging

[Previous lesson](01-observability.md) · [Module index](README.md) · [Next lesson](03-metrics.md)

**Before you start.** Read a JSON record and recognize a request ID.

**Learning objective.** Design searchable booking events without exposing the full customer request.

## What it means

A **structured log** records events using named fields such as event type, timestamp, severity, outcome and trace ID. It is easier to filter and compare than free-form text alone.

## Why it matters

People diagnosing an incident need to group by operation, region or release quickly. Inconsistent wording and missing identifiers turn that into a manual search, while oversharing creates privacy and security risks.

## Everyday analogy

A box-office incident form has labeled blanks instead of a single paragraph. You still need a readable description, and not every blank should contain sensitive information.

## Follow a booking request

1. Log the booking result using a stable event name and fields for version, region and result category.
2. Include a safe correlation ID to join with a trace. Do not log card numbers, tokens, or raw user requests.
3. Record when an error becomes actionable, avoiding identical full-stack logs at each boundary unless needed.
4. Test that filtering works, and restrict access and retention according to the data class.

## Worked example

A dashboard sees 10,000 lines containing “error,” but one failed request logs separately at five layers. Those lines do not represent 10,000 unique customer failures. Count outcome metrics or unique safely correlated requests for impact, then use logs for detail.

## Decision walkthrough — Receive diagnostic event

A cinema records booking.completed with release, region, result and elapsed milliseconds. Use a stable operation ID for the business attempt and a separate trace ID for the request path. Three retries can create four traces for one intended purchase. Keep secrets and full payment details out of diagnostic records. If a release changes a field name, dashboards can silently lose events. Test the expected schema and count unknown results during rollout.

```mermaid
flowchart TD
  A["Receive diagnostic event"] --> B{"Required safe fields present?"}
  B -->|Yes| C["Emit structured record"]
  B -->|No| D["Apply approved field mapping"]
  D --> E{"Record passes schema?"}
  E -->|Yes| C
  E -->|No| F["Count rejected record without raw payload"]
```

**A second domain.** An airline records baggage scans by anonymous bag reference and station code. The station field supports grouped delay analysis. A passenger name adds privacy risk without helping locate the slow conveyor.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from collections import Counter
logs = [("X","timeout"),("X","success"),("Y","success")]
print(dict(Counter(r for _,r in logs)),len({i for i,_ in logs}))
```

Expected output

```text
{'timeout': 1, 'success': 2} 2
```

Three attempts belong to two operations. Keep both counts when measuring retries. Lab 19 supplies a request trace. Identify which field joins its spans to diagnostic logs and which links separate retries.

## Design tradeoffs and production signals

Choose stable field names and severity meanings. Sample high-volume low-value events carefully and retain representative failure information. Monitor dropped logs, parsing errors, volume, and known leakage indicators. Logs are evidence, not automatically complete audit records.

## Practice

A handler logs an exception at ERROR and then recovers successfully. Should the checkout failure SLI count it as a failed checkout?

<details>
<summary>Worked answer</summary>

No, if the user-visible result met the SLI. Record degraded internal behavior separately; use the final outcome for the user-facing indicator.

</details>

## Interview scenario

A developer wants to log every request body during an incident. What is a narrower alternative?

<details>
<summary>Worked answer</summary>

Capture the failing operation type, safe validation category, trace ID and deployment version. Use synthetic data to reproduce payload problems and restrict diagnostic access and retention.

</details>

## What to remember

Choose stable fields for the questions operators need to answer. Keep customer content out of routine logs.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://opentelemetry.io/docs/concepts/signals/logs/)
