# Feature Flags

[Previous lesson](19-rollbacks.md) · [Module index](README.md) · [Next lesson](21-security.md)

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

## Design tradeoffs and production signals

Use flags to control releases, not permanent accidental branches. Protect edits, document an owner and expiry, and test mixed flag states. Track configuration propagation, unknown defaults, old flag count and version-specific errors. Authorization and seat integrity must stand independently.

## Practice

A flag store is unreachable during release. Should every feature default on?

<details>
<summary>Worked answer</summary>

No. Pick a reviewed fallback for each behavior. For a risky new feature, defaulting off is often safer, while customer access control must remain enforced separately.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/azure-app-configuration/concept-feature-management)
