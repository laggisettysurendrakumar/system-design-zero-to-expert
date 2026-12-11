# Serverless Architecture

[Previous lesson](20-sidecar-pattern.md) · [Module index](README.md) · [Next module](../09-reliability-and-production/README.md)

## What it means

**Serverless** uses managed compute or services so a team does not manage individual server instances directly. A **function** is a common unit of managed execution. The platform scales and schedules it within documented limits; it still runs on servers and still needs an operating plan.

## Why it matters

Intermittent work can scale with demand and avoid idle capacity management. Startup time, concurrency, runtime limits and downstream capacity still shape whether a workload fits.

## Everyday analogy

A venue calls a shared staffing pool when an event happens rather than maintaining an entire additional crew. Staff can be requested on demand, but preparation takes time and the ticket counter still has a maximum safe capacity.

## Follow a booking request

1. Trigger a receipt function from a confirmed booking event and use a stable receipt ID.
2. Keep durable state outside the function process and account for invocation retries and duplicate events.
3. Set bounds on concurrency and downstream connection use so rapid scale-out does not overload storage or the booking database.
4. Measure cold-start latency, processing time and completion, and provide an operating path for stuck or long jobs.

## Worked example

Two hundred concurrent function executions each open five database connections. That could mean up to 1,000 sessions, even when the database supports only 200. Limit concurrency, reuse or broker connections suitably, and test bursts before increasing function scale.

## Design tradeoffs and production signals

Choose for event-driven or bursty tasks when runtime and cost match. An always-busy latency-sensitive service may be simpler on managed containers or stable processes. Verify the platform plan's current limits and billing rather than assuming all functions scale or freeze the same way. Monitor retries, throttles, cold starts and cost per successful job.

## Practice

Is an in-memory flag inside a function a reliable way to prevent a receipt job from repeating?

<details>
<summary>Worked answer</summary>

No. Invocations can run on different instances or after restarts. Use durable idempotency state or an external operation that safely recognizes the original request.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/azure-functions/functions-overview)
