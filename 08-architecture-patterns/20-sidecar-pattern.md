# Sidecar Pattern

[Previous lesson](19-backend-for-frontend.md) · [Module index](README.md) · [Next lesson](21-serverless-architecture.md)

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

## Design tradeoffs and production signals

Use for capabilities that benefit from per-instance lifecycle or locality. A shared service or a simple library may be enough for other needs. Monitor helper crashes, resource overhead, latency, backlog, and startup failures. Plan security boundaries when the two components share networking or files.

## Practice

A telemetry sidecar cannot upload logs for a minute. Should every booking call fail automatically?

<details>
<summary>Worked answer</summary>

Only if a verified business or compliance requirement says that request cannot proceed without a durable audit result. Ordinary telemetry should usually have bounded buffering or a graceful failure policy.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/sidecar)
