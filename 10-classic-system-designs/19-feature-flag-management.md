# Feature Flag Management System

[Previous case](18-distributed-cache.md) · [Case index](README.md) · [Next case](20-rag-application.md)

**Before you start.** Understand configuration, a percentage rollout and a stable customer ID.

**Learning objective.** Separate editing a flag from evaluating it and test what happens when distribution is delayed.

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

## High-level design (HLD)

An administrative service validates edits, records who approved them and publishes immutable revisions. A distribution service delivers snapshots to application instances. The local SDK evaluates a verified snapshot without a control-plane round trip per request. An instance keeps its last verified generation for an explicit period, then uses a safe default if it cannot refresh. An emergency switch still has propagation delay. Monitor the oldest active version and identify workers that have stopped checking in.

```mermaid
flowchart TD
  A["Authorized editor"] --> B["Configuration publisher"]
  B --> C["Revision and audit store"]
  B --> D["Snapshot distribution"]
  D --> E["Application SDK"]
  E --> F["Local feature decision"]
  F --> G["Revision telemetry"]
  G --> H["Rollout monitor"]
```

## Low-level design (LLD) and data model

Define Flag(environment, key, owner, expiresAt, fallback), Revision(flagId, number, ruleSet, approvedBy) and ClientStatus(instance, revision, observedAt). Require an expected revision on edits. Validate rule ordering, supported types and fallback behavior before swapping the whole snapshot. Compute a stable bucket from the flag’s rollout seed and the authorized subject ID. Use an explicit override before percentage targeting and a safe default when required context is absent. Roll back by publishing a newer revision containing the last good rules.

## Cinema walkthrough

1. The cinema exposes a new seat map to 5% of accounts. Account 42 receives the same decision across devices because both use the same seed and account identity.
2. Increase the threshold to 20% without changing the seed. The original cohort stays included. Keep one decision during an in-flight checkout.
3. Rendering errors rise. Publish a newer revision disabling the map, verify adoption and compare checkout outcomes. The booking service continues enforcing seat ownership regardless of the flag.

**Compare another domain.** A learning platform trials a new grading interface. A flag can change layout but cannot grant permission to edit grades. Evaluate authorization independently and remove the experiment after the decision is made.

## Cost model and scaling stages

At 20,000 evaluations per second a remote check per evaluation would mean 72 million calls per hour. With 200 instances polling every 30 seconds, there are 24,000 snapshot checks per hour. At an illustrative 0.50 units per million requests that is 36 versus 0.012 units before transfer and distribution costs. Polling alone cannot promise a five-second emergency cutoff.

1. **Start.** Begin with typed flags, explicit defaults, ownership and expiry dates.
2. **Scale.** Distribute authenticated revisions, cache locally and add push notifications when the measured freshness target demands them.
3. **Recover.** Reject malformed or older snapshots, fall back according to the flag’s policy and verify recovery by instance revision and business outcomes.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
buckets = [2,4,5,19,20,91]
initial = {b for b in buckets if b<5}
expanded = {b for b in buckets if b<20}
print(sorted(initial),sorted(expanded),initial<=expanded)
```

Expected output

```text
[2, 4] [2, 4, 5, 19] True
```

The six buckets illustrate boundaries, not a representative population. A bucket equal to the threshold stays outside. In Lab 22 compare the preview before and after changing the switch and identify which decisions should stay stable for one request.

## Tradeoffs and production signals

Local evaluation saves latency but trades central immediacy for propagation lag. Protect the administrative plane and limit who can launch a full rollout. A feature flag is not a security permission. Test stale snapshots, configuration corruption and incompatible rollback.

## Practice

A bug is fixed by turning a flag off, but one region still serves the feature. What signals confirm mitigation?

<details>
<summary>Worked answer</summary>

Check config versions and actual evaluations in-region, then verify the user-facing path. The admin write alone proves only that the control-plane record changed.

</details>

## Interview scenario

An operator disables a feature but three clients still use it. What evidence would you examine?

<details>
<summary>Worked answer</summary>

Compare published revision, client revision, last refresh, environment and local overrides. Apply the documented stale-config fallback and verify the affected cohort. Treat rollback as complete only when adoption and user outcomes agree.

</details>

## What to remember

Keep evaluation local, changes auditable and stale behavior explicit. Measure rollout coverage instead of assuming publication equals adoption.

## Further reading and practice

[C# lab — feature flags](../hands-on-labs/csharp/22-feature-flags/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/azure-app-configuration/concept-feature-management)
