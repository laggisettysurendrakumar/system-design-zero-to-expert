# Rolling Deployments

[Previous lesson](15-ci-cd.md) · [Module index](README.md) · [Next lesson](17-blue-green-deployments.md)

**Before you start.** Calculate capacity from ready instances.

**Learning objective.** Select a rolling batch size that preserves service during replacement.

## What it means

A **rolling deployment** replaces a set of running instances in batches, keeping some instances available at each step. For a while, old and new versions can serve the same live system.

## Why it matters

It avoids switching the whole fleet at once and can preserve capacity during upgrades. Mixed versions introduce compatibility requirements for APIs, database records, messages and sessions.

## Everyday analogy

A theater closes one ticket counter for upgrades while the rest stay open. New and old counters must both recognize the same tickets until the renovation is complete.

## Follow a booking request

1. Maintain enough available booking instances while starting a batch of the new version.
2. Wait for meaningful readiness before letting new instances serve traffic. Drain old instances so in-flight work can finish where possible.
3. Keep shared data and events backward compatible during overlap.
4. Pause when user-facing error or latency gates fail, and revert only if the data state still supports older code.

## Worked example

Ten instances safely serve 100 requests/s each. If two old instances are removed before replacements are ready, temporary capacity is about 800/s. A 900/s launch would overload them. Add surge capacity or choose a smaller unavailable batch.

## Decision walkthrough — Replace next worker

The cinema has ten ready instances rated at 100 requests per second each. Removing two at once leaves 800. At 850 requests per second, the remaining instances face a 50-request deficit. Start a replacement before removal or remove one at a time. Wait until startup work finishes, then admit the new instance, stop new assignments to the old one and drain outstanding holds. If errors rise, pause while enough healthy instances still remain.

```mermaid
flowchart TD
  A["Replace next worker"] --> B{"Ready capacity survives removal?"}
  B -->|Yes| C["Drain old worker"]
  B -->|No| D["Start additional replacement"]
  D --> E{"Replacement passes readiness?"}
  E -->|Yes| C
  E -->|No| F["Pause rollout"]
```

**A second domain.** An online examination site refreshes servers during a timed test. Preserve answers outside the retiring process and let clients reconnect by session ID. A healthy replacement cannot restore answers held only in old memory.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for removed in [0,1,2]:
    remaining = (10-removed)*100
    print(remaining-850,end=" ")
```

Expected output

```text
150 50 -50
```

Positive values are spare requests per second under the tested mix. In Lab 21 locate readiness and deployment settings. Check how many instances can be unavailable before capacity falls below demand.

## Design tradeoffs and production signals

Validate readiness, rollout batch size, mixed versions and client connection draining. Track resource saturation and outcome metrics per version; a healthy fleet average can hide failures on the new batch. Rolling back code does not automatically reverse database changes.

## Practice

The new code works, but old instances cannot read data it writes. Is rolling still safe?

<details>
<summary>Worked answer</summary>

No. Old and new will coexist. Make the write format compatible or choose a staged migration that avoids exposing unsupported data to old code.

</details>

## Interview scenario

Can a new worker that answers a basic health check still be unsafe?

<details>
<summary>Worked answer</summary>

It might be missing schema compatibility, working credentials or a warm connection pool. Test representative requests and observe errors by release before continuing.

</details>

## What to remember

Use ready capacity and observed user outcomes to advance the rollout. A started process is only one milestone.

## Further reading and practice

[C# lab — kubernetes deployment](../hands-on-labs/csharp/21-kubernetes-deployment/README.md)

[Primary reading](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
