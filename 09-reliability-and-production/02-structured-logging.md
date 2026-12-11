# Structured Logging

[Previous lesson](01-observability.md) · [Module index](README.md) · [Next lesson](03-metrics.md)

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

## Design tradeoffs and production signals

Choose stable field names and severity meanings. Sample high-volume low-value events carefully and retain representative failure information. Monitor dropped logs, parsing errors, volume, and known leakage indicators. Logs are evidence, not automatically complete audit records.

## Practice

A handler logs an exception at ERROR and then recovers successfully. Should the checkout failure SLI count it as a failed checkout?

<details>
<summary>Worked answer</summary>

No, if the user-visible result met the SLI. Record degraded internal behavior separately; use the final outcome for the user-facing indicator.

</details>

[Primary reading](https://opentelemetry.io/docs/concepts/signals/logs/)
