# Serverless Architecture

[Previous lesson](20-sidecar-pattern.md) · [Module index](README.md) · [Next module](../09-reliability-and-production/README.md)

**Before you start.** Understand an event trigger and duplicate delivery.

**Learning objective.** Estimate function concurrency and keep receipt creation safe under replay.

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

## Decision walkthrough — Handle receipt trigger

A cinema invokes one receipt function per confirmed booking. At 150 invocations per second and 400 ms mean execution time, steady concurrency is roughly 60. If storage slows to two seconds, concurrency rises toward 300 unless capped. Limit parallel writes to downstream capacity and let a durable queue absorb brief bursts. A worker that times out after uploading must look up the stable receipt key and verify the file before trying again.

```mermaid
flowchart TD
  A["Handle receipt trigger"] --> B{"Verified result already exists?"}
  B -->|Yes| C["Complete invocation"]
  B -->|No| D["Create under stable key"]
  D --> E{"Result verified?"}
  E -->|Yes| C
  E -->|No| F["Retry within delivery policy"]
```

**A second domain.** A photo site creates thumbnails after upload. Key the result by original version and requested size. A replacement photo must create a new thumbnail even when the file name is unchanged. Keep generated images outside the source trigger to avoid recursive calls.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
rate = 150
for ms in [400,1000,2000]:
    print(rate*ms//1000,end=" ")
```

Expected output

```text
60 150 300
```

The estimate assumes stable throughput and excludes additional retries. Lab 13 models idempotent event handling locally. The function runtime can change while the business identity remains stable.

## Design tradeoffs and production signals

Choose for event-driven or bursty tasks when runtime and cost match. An always-busy latency-sensitive service may be simpler on managed containers or stable processes. Verify the platform plan's current limits and billing rather than assuming all functions scale or freeze the same way. Monitor retries, throttles, cold starts and cost per successful job.

## Practice

Is an in-memory flag inside a function a reliable way to prevent a receipt job from repeating?

<details>
<summary>Worked answer</summary>

No. Invocations can run on different instances or after restarts. Use durable idempotency state or an external operation that safely recognizes the original request.

</details>

## Interview scenario

What if the database allows only 80 simultaneous jobs at two seconds each?

<details>
<summary>Worked answer</summary>

At full use that supports about 40 jobs per second. At 150 arrivals, backlog grows by about 110 per second. Improve service time, increase tested capacity or reduce admission. More functions alone cannot fix it.

</details>

## What to remember

Managed execution still needs concurrency budgeting, durable progress and duplicate-safe effects.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/azure-functions/functions-overview)
