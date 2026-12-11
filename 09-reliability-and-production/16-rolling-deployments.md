# Rolling Deployments

[Previous lesson](15-ci-cd.md) · [Module index](README.md) · [Next lesson](17-blue-green-deployments.md)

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

## Design tradeoffs and production signals

Validate readiness, rollout batch size, mixed versions and client connection draining. Track resource saturation and outcome metrics per version; a healthy fleet average can hide failures on the new batch. Rolling back code does not automatically reverse database changes.

## Practice

The new code works, but old instances cannot read data it writes. Is rolling still safe?

<details>
<summary>Worked answer</summary>

No. Old and new will coexist. Make the write format compatible or choose a staged migration that avoids exposing unsupported data to old code.

</details>

[Primary reading](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
