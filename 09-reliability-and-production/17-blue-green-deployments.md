# Blue-Green Deployments

[Previous lesson](16-rolling-deployments.md) · [Module index](README.md) · [Next lesson](18-canary-deployments.md)

**Before you start.** Know the difference between changing traffic and changing stored data.

**Learning objective.** Verify that the old environment can still serve after switching back.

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

## Decision walkthrough — Switch to green

Blue is the current cinema deployment. Green adds a pending-review booking state. Before allowing green to write it, test whether blue can read, display and safely process that state. If blue treats unknown as canceled, a traffic reversal could release paid inventory. Introduce a compatible reader first or keep new writes disabled until the rollback path is ready. Maintaining two fleets of eight instances means 16 instances during overlap. The shared database may see both connection pools.

```mermaid
flowchart TD
  A["Switch to green"] --> B{"Rollback can read new data?"}
  B -->|Yes| C["Enable new traffic"]
  B -->|No| D["Deploy compatibility reader"]
  D --> E{"Reverse-path checks pass?"}
  E -->|Yes| C
  E -->|No| F["Keep new write path disabled"]
```

**A second domain.** A school tests a new results portal against a safe dataset before routing students. After cutover, grade changes must remain visible if the previous portal returns. An old database snapshot cannot replace current grades.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
blue = {"held","paid","cancelled"}
green_writes = {"paid","review"}
print(sorted(green_writes-blue),end=" ")
blue.add("review")
print(green_writes<=blue)
```

Expected output

```text
['review'] True
```

Recognizing a name is only a first check. Verify actual transitions for that state. In Lab 22 consider gating the new writer independently of routing traffic to green.

## Design tradeoffs and production signals

Budget for duplicate environments and route-propagation/disconnection behavior. Monitor both versions and ensure caches and shared resources do not make testing unrealistically warm. A blue-green switch does not automatically mean zero downtime or zero data risk.

## Practice

Why might green pass all tests without customer traffic but fail after the switch?

<details>
<summary>Worked answer</summary>

Its database pool, caches and third-party quota may not be prepared for real traffic. Validate representative load and monitor progressive exposure if a full switch carries too much risk.

</details>

## Interview scenario

Why keep blue running after switching the route?

<details>
<summary>Worked answer</summary>

Existing connections may drain slowly and a rapid return may be needed. Define an observation period and retire blue only after confirming current data and configuration remain recoverable.

</details>

## What to remember

A traffic switch is reversible only when the old application still understands the resulting state.

## Further reading and practice

[C# lab — feature flags](../hands-on-labs/csharp/22-feature-flags/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/operational-excellence/safe-deployments)
