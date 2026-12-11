# Blue-Green Deployments

[Previous lesson](16-rolling-deployments.md) · [Module index](README.md) · [Next lesson](18-canary-deployments.md)

## What it means

A **blue-green deployment** uses two environments. One serves live traffic while the other receives the next release and is verified. Routing is moved to the new environment when it is ready, while the old one can be kept briefly as a fallback.

## Why it matters

It gives an environment in which to verify the release before traffic moves. A quick route switch can help recovery, but only if the switched-away environment can accept the current data and sessions.

## Everyday analogy

A theater prepares a second box office before turning the signs toward it. The old counter can reopen fast, provided it still understands the tickets sold at the new one.

## Follow a booking request

1. Prepare green using a verified release and compatible configuration.
2. Verify dependencies and capacity with safe test or read-only shadow traffic where appropriate.
3. Move traffic deliberately and monitor checkout results, latency and resource behavior.
4. Preserve blue temporarily and prove whether routing back is safe after green has written data. Drain old requests or keep them safe during transition.

## Worked example

Green writes a new booking state the blue code cannot read. Switching DNS back after a fault won't repair that mismatch. Use an expand-and-contract change that preserves both readers, or design a verified data recovery and roll-forward plan.

## Design tradeoffs and production signals

Budget for duplicate environments and route-propagation/disconnection behavior. Monitor both versions and ensure caches and shared resources do not make testing unrealistically warm. A blue-green switch does not automatically mean zero downtime or zero data risk.

## Practice

Why might green pass all tests without customer traffic but fail after the switch?

<details>
<summary>Worked answer</summary>

Its database pool, caches and third-party quota may not be prepared for real traffic. Validate representative load and monitor progressive exposure if a full switch carries too much risk.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/operational-excellence/safe-deployments)
