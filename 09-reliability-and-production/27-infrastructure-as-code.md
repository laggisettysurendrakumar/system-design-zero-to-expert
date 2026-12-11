# Infrastructure as Code

[Previous lesson](26-chaos-engineering.md) · [Module index](README.md) · [Next lesson](28-cloud-cost-optimization.md)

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

## Design tradeoffs and production signals

Use small reviewable changes and reusable modules where helpful. Test restores and imports, and keep secrets out of ordinary definitions. Watch plan surprises, drift age, failed applies and recovery readiness. An approved plan is not proof that apply completed or workloads are healthy.

## Practice

Does moving infrastructure into code mean releases no longer need review?

<details>
<summary>Worked answer</summary>

No. Code makes changes visible and repeatable. Review expected effects, verify safe permissions, and confirm the actual state and workload after application.

</details>

[Primary reading](https://developer.hashicorp.com/terraform/intro)
