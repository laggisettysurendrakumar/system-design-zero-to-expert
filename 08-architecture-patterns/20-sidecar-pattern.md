# Sidecar Pattern

[Previous lesson](19-backend-for-frontend.md) · [Module index](README.md) · [Next lesson](21-serverless-architecture.md)

**Before you start.** Understand that two processes can share a deployment lifecycle.

**Learning objective.** Decide whether a companion process should block the booking service when it fails.

## What it means

A **sidecar** is a helper component deployed alongside an application instance. It provides a supporting capability such as telemetry collection, proxying, or renewing local credentials without putting that implementation inside the main application.

## Why it matters

Teams can reuse a helper across applications and change it independently from their business code. It still shares some runtime, network or resource constraints with the colocated application.

## Everyday analogy

A motorcycle's sidecar travels with it and carries equipment. It can be built separately, but an overloaded sidecar still affects the vehicle.

## Follow a booking request

1. Deploy Booking alongside a telemetry collector or local proxy. Define how the two communicate and which capabilities are required for startup.
2. Give the helper its own CPU and memory budgets. Avoid letting a logging backlog block the booking path without a deliberate policy.
3. Decide what happens when the helper restarts or the application shuts down.
4. Roll out and observe the helper as a real production dependency, not an invisible library.

## Worked example

On 50 booking replicas, a sidecar requesting 100 MiB adds roughly 5,000 MiB of scheduled memory before other resource costs. It may still be worthwhile, but compare a shared collector if the isolation and latency needs permit.

## Decision walkthrough — Start application

The cinema sends traces to a collector alongside each booking instance. If export slows, a bounded buffer can absorb short interruptions. Once full, count dropped diagnostics and preserve checkout availability if the data is optional. A required local network proxy needs a different readiness rule. If it cannot enforce required routing, withhold new traffic until it recovers. Test shutdown ordering so the companion stays available while the app drains.

```mermaid
flowchart TD
  A["Start application"] --> B{"Required companion ready?"}
  B -->|Yes| C["Admit traffic"]
  B -->|No| D["Check whether function is optional"]
  D --> E{"Safe degraded mode allowed?"}
  E -->|Yes| C
  E -->|No| F["Remain unready"]
```

**A second domain.** A document conversion worker runs a local format helper. At 60 replicas with a 75 MiB helper, total helper memory is 4,500 MiB. A shared service can reduce duplication but adds network calls and a wider failure domain.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
replicas = 60
for helper in [50,75,100]:
    print(replicas*helper,end=" ")
```

Expected output

```text
3000 4500 6000
```

Results are MiB reserved across the fleet before application memory. Lab 19 follows telemetry through a request. Sketch where a local collector would sit and how you would detect export loss.

## Design tradeoffs and production signals

Use for capabilities that benefit from per-instance lifecycle or locality. A shared service or a simple library may be enough for other needs. Monitor helper crashes, resource overhead, latency, backlog, and startup failures. Plan security boundaries when the two components share networking or files.

## Practice

A telemetry sidecar cannot upload logs for a minute. Should every booking call fail automatically?

<details>
<summary>Worked answer</summary>

Only if a verified business or compliance requirement says that request cannot proceed without a durable audit result. Ordinary telemetry should usually have bounded buffering or a graceful failure policy.

</details>

## Interview scenario

How could a logging companion cause checkout latency?

<details>
<summary>Worked answer</summary>

A synchronous exporter can block when its queue fills. Isolate work, enforce resource limits and compare application latency with queue depth during a simulated exporter pause.

</details>

## What to remember

Specify startup, failure and shutdown behavior for each companion. Multiply its cost by the replica count.

## Further reading and practice

[C# lab — opentelemetry tracing](../hands-on-labs/csharp/19-opentelemetry-tracing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/sidecar)
