# CI/CD

[Previous lesson](14-rpo-and-rto.md) · [Module index](README.md) · [Next lesson](16-rolling-deployments.md)

## What it means

**Continuous integration (CI)** combines small changes frequently and checks them automatically. **Continuous delivery** keeps tested releases ready to deploy; **continuous deployment** goes further by automatically promoting qualifying changes to production. These practices need reliable tests and recovery, not only a pipeline.

## Why it matters

Small, checked releases are easier to diagnose. A pipeline can prevent inconsistent manual steps and make releases reproducible, but automating a bad procedure makes mistakes faster too.

## Everyday analogy

A theater rehearses each scene change, checks costumes, and keeps the next production ready. Opening night can still require a separate decision, just as delivery differs from deployment.

## Follow a booking request

1. On a booking change, build an immutable release artifact and run unit, integration, contract and migration checks appropriate to the change.
2. Promote the same artifact into a representative environment and verify seat correctness and rollback compatibility.
3. Expose production traffic gradually where useful, with monitored outcome gates.
4. Keep an audit of artifact, configuration, tests and rollout. If a gate fails, pause and follow the rollback or roll-forward plan.

## Worked example

Tests pass but a new worker expects a database column removed by its counterpart. A release pipeline should exercise the old and new versions against the migration overlap, not run only tests of one current version.

## Design tradeoffs and production signals

Measure build feedback time, failed deployments, recovery, and change size. Keep environment differences explicit. Treat credentials and production permissions carefully, scope release agents, and protect integrity of artifacts. Do not treat high deployment frequency as a goal detached from reliability.

## Practice

Does automatically building every commit mean you are practicing continuous deployment?

<details>
<summary>Worked answer</summary>

No. That is a CI activity. Continuous deployment additionally sends qualifying changes to production automatically with appropriate safeguards.

</details>

[Primary reading](https://learn.microsoft.com/en-us/devops/develop/what-is-continuous-integration)
