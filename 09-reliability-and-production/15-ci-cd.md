# CI/CD

[Previous lesson](14-rpo-and-rto.md) · [Module index](README.md) · [Next lesson](16-rolling-deployments.md)

**Before you start.** Distinguish source code, a built artifact and a running deployment.

**Learning objective.** Design release checks that catch incompatible old and new components.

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

## Decision walkthrough — Evaluate release

A cinema worker reads the old price column while a new API writes a replacement. Each new component can pass isolated tests and still break the old worker. Add the new column, support both representations during migration, backfill historical rows and compare results. Test mixed versions before retiring the original column. Build once and promote the same artifact so that measured results apply to the deployed code.

```mermaid
flowchart TD
  A["Evaluate release"] --> B{"Required compatibility tests pass?"}
  B -->|Yes| C["Promote tested artifact"]
  B -->|No| D["Identify incompatible reader or writer"]
  D --> E{"Rebuilt candidate passes gates?"}
  E -->|Yes| C
  E -->|No| F["Block deployment"]
```

**A second domain.** A delivery platform changes a label schema used by three producers and four consumers. Twelve current pairings may need verification. Include archived examples because queued work can outlive an application release.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
readers = {"old":{"price"},"new":{"price_v2"}}
for fields in [{"price"},{"price","price_v2"},{"price_v2"}]:
    print(sorted(k for k,v in readers.items() if v<=fields),end=" ")
```

Expected output

```text
['old'] ['new', 'old'] ['new']
```

Both readers work only in the middle schema under this simplified contract. Field presence alone cannot prove equal meaning. Lab 20 provides two services whose interface can be tested across versions.

## Design tradeoffs and production signals

Measure build feedback time, failed deployments, recovery, and change size. Keep environment differences explicit. Treat credentials and production permissions carefully, scope release agents, and protect integrity of artifacts. Do not treat high deployment frequency as a goal detached from reliability.

## Practice

Does automatically building every commit mean you are practicing continuous deployment?

<details>
<summary>Worked answer</summary>

No. That is a CI activity. Continuous deployment additionally sends qualifying changes to production automatically with appropriate safeguards.

</details>

## Interview scenario

A production rollout fails even though staging passed. What would you compare?

<details>
<summary>Worked answer</summary>

Compare artifact digest, configuration shape, migration state and dependency versions. Stop rollout, restore a compatible release and reproduce the difference in an isolated test.

</details>

## What to remember

Test compatible combinations during the transition and promote the same verified artifact.

## Further reading and practice

[C# lab — docker microservices](../hands-on-labs/csharp/20-docker-microservices/README.md)

[Primary reading](https://learn.microsoft.com/en-us/devops/develop/what-is-continuous-integration)
