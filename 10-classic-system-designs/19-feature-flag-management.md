# Feature Flag Management System

[Previous case](18-distributed-cache.md) · [Case index](README.md) · [Next case](20-rag-application.md)

## What we are building

A feature flag platform lets authorized teams change feature exposure independently of releasing code. The control plane manages rules; a data plane evaluates them quickly for production requests.

## Scope and promises

Support staged releases, off switches, per-environment rules and an audit trail. Assume 20,000 flag evaluations/s across services and at most few administrative edits per minute. Evaluation must continue with safe defaults when the control plane is temporarily offline.

## Size the first version

If each request evaluates four flags, 5,000 requests/s create 20,000 evaluations/s. Avoid a central network request for each one: distribute small versioned snapshots or updates and evaluate locally when appropriate. Measure propagation lag as well as evaluation latency.

## API and stored state

Administrative APIs require scoped access, optimistic revision checks, and audited approvals for sensitive changes. SDKs fetch versioned signed or authenticated configuration snapshots. Store flag key, owner, expiry, targeting rules, version and safe default per environment.

## Follow the request

1. Validate and store a reviewed change, then publish a new immutable configuration version.
2. Services receive the update and evaluate a stable rule against allowed attributes, with no secrets embedded in client configuration.
3. Use a stable cohort hash for percent rollout, and record why a flag value applied without collecting unnecessary identifiers.
4. Verify propagation across regions, declare defaults and expiry behavior, and remove flags after use.

## Failure and recovery

A kill switch is changed, but disconnected services still run cached rules. A dashboard showing “saved” is not proof of effect. Identify stale instances and use bounded defaults or an independent emergency control for critical paths. Measure evaluation version distribution, audit coverage and exposure per cohort.

## Tradeoffs and production signals

Local evaluation saves latency but trades central immediacy for propagation lag. Protect the administrative plane and limit who can launch a full rollout. A feature flag is not a security permission. Test stale snapshots, configuration corruption and incompatible rollback.

## Practice

A bug is fixed by turning a flag off, but one region still serves the feature. What signals confirm mitigation?

<details>
<summary>Worked answer</summary>

Check config versions and actual evaluations in-region, then verify the user-facing path. The admin write alone proves only that the control-plane record changed.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/azure-app-configuration/concept-feature-management)
