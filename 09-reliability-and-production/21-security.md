# Security

[Previous lesson](20-feature-flags.md) · [Module index](README.md) · [Next lesson](22-secrets-management.md)

## What it means

In system design, **security** protects who may use a service, what they may do, and whether information remains accurate and appropriately private. **Authentication** establishes an identity; **authorization** answers whether that identity may perform a particular action.

## Why it matters

A booking page can respond quickly and still reveal another customer's receipt or let an unauthorized caller change inventory. Design permission and data boundaries before treating the feature as ready.

## Everyday analogy

A theater checks tickets, limits access to the cash office and keeps private receipts out of the lobby. A uniform alone should not give someone access to every room.

## Follow a booking request

1. Identify assets such as booking ownership, payment references and staff controls. Draw where data crosses between users and services.
2. Authenticate callers, authorize actions against the requested resource, and validate input on the service boundary.
3. Protect transport, restrict credential scope, and log security-relevant outcomes without storing secrets.
4. Verify approved and denied cases in tests, and keep a process for patching, access review and incident response.

## Worked example

A receipt route verifies that the caller is signed in, but correctness also requires checking the caller can access that booking. Test two synthetic accounts with separate receipts and expect the unrelated account to be denied. An unpredictable receipt ID alone is not authority.

## Design tradeoffs and production signals

Use defense in depth, a clear threat model and narrowly scoped service identities. Monitor access denials, policy changes and audit coverage while protecting telemetry. Consider availability as well as confidentiality and integrity. Keep testing focused on controlled, authorized cases.

## Practice

Does encrypting a receipt in transit prove the person receiving it may see it?

<details>
<summary>Worked answer</summary>

No. Encryption protects the channel. Authorization still has to check whether that authenticated caller is allowed access to that receipt.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/security/)
