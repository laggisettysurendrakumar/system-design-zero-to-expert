# Feature Flags

[Previous lesson](19-rollbacks.md) · [Module index](README.md) · [Next lesson](21-security.md)

**Before you start.** Know how deployment differs from configuration.

**Learning objective.** Release a preview to a stable cohort and choose its behavior when configuration is missing.

## What it means

A **feature flag** lets code choose between behaviors at runtime without issuing a new release for each switch. Flags can support gradual exposure, temporary disablement or operational fallback. They are not a replacement for authorization rules.

## Why it matters

The team can ship code separately from enabling a feature, test a cohort, or stop a faulty optional change quickly. Each flag also creates combinations of behavior and a setting that must be owned and secured.

## Everyday analogy

A theater installs a new self-check-in desk but leaves the switch off until staff are ready. If it causes trouble, switching it off redirects people to the normal counter, but it does not undo already issued tickets.

## Follow a booking request

1. Put the new public seat-map display behind a flag with an explicit safe default.
2. Choose independent cohorts and record which choice was evaluated for each request without logging unnecessary identities.
3. Monitor the new path and disable it if it breaches its guardrails.
4. Test behavior when flag configuration is unavailable, and remove temporary flags after rollout or abandonment.

## Worked example

A new display is enabled for 10%, but both display versions depend on the same backend query. If that new query saturates the shared database, the other 90% can be affected. Use resource limits and version-level observation; a percentage flag is not a complete bulkhead.

## Decision walkthrough — Open seat map

The cinema deploys a new map renderer with its flag off. Enable it for a stable 5% of eligible accounts and compare rendering failures with the old path. Among 20,000 accounts that is about 1,000 participants under uniform assignment. Request volume may differ because frequent buyers visit repeatedly. Keep the decision stable during checkout. If configuration is unavailable, fall back to the supported renderer. Test that switching off restores the old display even after the new renderer has produced cached data.

```mermaid
flowchart TD
  A["Open seat map"] --> B{"Eligible and preview enabled?"}
  B -->|Yes| C["Render preview"]
  B -->|No| D["Refresh missing configuration"]
  D --> E{"Verified preview eligibility?"}
  E -->|Yes| C
  E -->|No| F["Render established map"]
```

**A second domain.** A school pilots a timetable view for one class. A teacher can compare both views using a test account. Retire the flag and unused path after acceptance so later timetable changes need only one implementation.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from hashlib import sha256
def bucket(account):
    return int(sha256(account.encode()).hexdigest(),16)%100
cohort = [bucket(str(i))<5 for i in range(1000)]
print(len(cohort),cohort==[bucket(str(i))<5 for i in range(1000)])
```

Expected output

```text
1000 True
```

The comparison verifies repeatability, not an exact cohort size. Change the threshold while keeping the same bucket to expand consistently. Lab 22 demonstrates changing checkout behavior without a fresh deployment.

## Design tradeoffs and production signals

Use flags to control releases, not permanent accidental branches. Protect edits, document an owner and expiry, and test mixed flag states. Track configuration propagation, unknown defaults, old flag count and version-specific errors. Authorization and seat integrity must stand independently.

## Practice

A flag store is unreachable during release. Should every feature default on?

<details>
<summary>Worked answer</summary>

No. Pick a reviewed fallback for each behavior. For a risky new feature, defaulting off is often safer, while customer access control must remain enforced separately.

</details>

## Interview scenario

Can a client-side preview flag authorize a refund?

<details>
<summary>Worked answer</summary>

No. A flag controls exposure. The service must verify the caller’s permission and the booking state on every refund. Keep the established controls on both paths.

</details>

## What to remember

Give each flag a safe default, a measurable rollout goal and a removal date.

## Further reading and practice

[C# lab — feature flags](../hands-on-labs/csharp/22-feature-flags/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/azure-app-configuration/concept-feature-management)
