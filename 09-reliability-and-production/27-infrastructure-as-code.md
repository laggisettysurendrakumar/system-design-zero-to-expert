# Infrastructure as Code

[Previous lesson](26-chaos-engineering.md) · [Module index](README.md) · [Next lesson](28-cloud-cost-optimization.md)

**Before you start.** Recognize a configuration file and a running resource.

**Learning objective.** Compare desired and observed state and decide which differences need review.

## What it means

**Infrastructure as code (IaC)** describes resources and configuration in versioned files so they can be planned, reviewed and applied consistently. **Drift** is the difference between the declared setup and the live environment.

## Why it matters

A booking system needs predictable network, storage and recovery resources. Manual changes made in a hurry can be forgotten, impossible to repeat elsewhere, or undone by later automation.

## Everyday analogy

A theater keeps its approved floor plan and wiring diagram in revision control. Renovation follows the plan, and someone checks when a wall has moved without the drawing being updated.

## Follow a booking request

1. Describe booking network rules, runtime resources, and managed service settings in versioned definitions.
2. Review the proposed plan before application, especially deletions, replacement and public access changes.
3. Apply using scoped deployment identity and protect state, which can contain sensitive data and resource references.
4. Detect drift and decide intentionally whether to adopt a live change or restore the declared configuration.

## Worked example

Someone increases a queue limit during an incident. If the declared setting remains old, the next release may undo the mitigation. Record the emergency change, decide the lasting value, update the code and verify the next plan.

## Decision walkthrough — Review infrastructure change

The cinema declares three booking replicas in a versioned definition. A responder temporarily raises the live count to five during a premiere. The next reconciliation may remove two instances. If each supports 100 requests per second and demand is 420, reverting immediately creates a 120-request deficit. Review why the drift exists. Update the declared capacity or wait for demand to fall before applying the change. Preserve the state history and review any proposed resource replacement separately.

```mermaid
flowchart TD
  A["Review infrastructure change"] --> B{"Plan matches intended capacity?"}
  B -->|Yes| C["Apply approved change and verify"]
  B -->|No| D["Investigate drift"]
  D --> E{"Reviewed plan now safe?"}
  E -->|Yes| C
  E -->|No| F["Defer potentially disruptive change"]
```

**A second domain.** A university builds repeatable practice environments from shared definitions. Student work must live outside replaceable compute. Preview changes with a disposable environment before updating a persistent class workspace.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
desired = {"api":3,"worker":2}
actual = {"api":5,"worker":2}
print({k:actual[k]-v for k,v in desired.items() if actual[k]!=v})
```

Expected output

```text
{'api': 2}
```

The result reports extra live replicas without changing anything. Lab 21 provides a deployment definition. Identify which fields express desired state and which runtime values belong to the platform.

## Design tradeoffs and production signals

Use small reviewable changes and reusable modules where helpful. Test restores and imports, and keep secrets out of ordinary definitions. Watch plan surprises, drift age, failed applies and recovery readiness. An approved plan is not proof that apply completed or workloads are healthy.

## Practice

Does moving infrastructure into code mean releases no longer need review?

<details>
<summary>Worked answer</summary>

No. Code makes changes visible and repeatable. Review expected effects, verify safe permissions, and confirm the actual state and workload after application.

</details>

## Interview scenario

Does restoring yesterday’s definition restore yesterday’s data?

<details>
<summary>Worked answer</summary>

No. Declarations describe resources and settings. Recover data through backups or replicas, verify it and reconnect the intended application version. A replacement plan may destroy current state.

</details>

## What to remember

Review drift before reconciling it and keep resource recovery separate from data restoration.

## Further reading and practice

[C# lab — kubernetes deployment](../hands-on-labs/csharp/21-kubernetes-deployment/README.md)

[Primary reading](https://developer.hashicorp.com/terraform/intro)
