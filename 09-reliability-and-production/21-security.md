# Security

[Previous lesson](20-feature-flags.md) · [Module index](README.md) · [Next lesson](22-secrets-management.md)

**Before you start.** Recognize a caller identity and a protected record.

**Learning objective.** Separate identity, permission and object ownership in a booking request.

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

## Decision walkthrough — Request private receipt

A buyer signs in and requests a receipt. The cinema must verify the accepted identity, the tenant, the permitted operation and the requested booking’s ownership. A valid login alone cannot decide who owns B42. A staff member may have a separate support policy with limited fields. Define an explicit decision for missing ownership information. If lookup fails, withhold the receipt and record a safe reason code. Two tenants, two roles and two ownership cases already yield eight basic test combinations.

```mermaid
flowchart TD
  A["Request private receipt"] --> B{"Identity and ownership verified?"}
  B -->|Yes| C["Return permitted fields"]
  B -->|No| D["Check explicit support authorization"]
  D --> E{"Scoped access approved?"}
  E -->|Yes| C
  E -->|No| F["Withhold private record"]
```

**A second domain.** A school portal lets students read their own reports and teachers read assigned classes. Moving a teacher to another class changes the allowed records even if their sign-in still works. Reevaluate current assignments at the service boundary.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def allowed(tenant,owner,user):
    return tenant=="cinema7" and owner==user
print([allowed(t,"A",u) for t,u in [("cinema7","A"),("cinema7","B"),("other","A")]])
```

Expected output

```text
[True, False, False]
```

This pure policy example assumes an already authenticated user and trusted booking metadata. It omits staff privileges. Lab 02 demonstrates identity handling. Identify where an application still needs a record ownership decision.

## Design tradeoffs and production signals

Use defense in depth, a clear threat model and narrowly scoped service identities. Monitor access denials, policy changes and audit coverage while protecting telemetry. Consider availability as well as confidentiality and integrity. Keep testing focused on controlled, authorized cases.

## Practice

Does encrypting a receipt in transit prove the person receiving it may see it?

<details>
<summary>Worked answer</summary>

No. Encryption protects the channel. Authorization still has to check whether that authenticated caller is allowed access to that receipt.

</details>

## Interview scenario

How would you investigate a rejected receipt without collecting private ticket contents?

<details>
<summary>Worked answer</summary>

Record a correlation ID, policy version and broad decision category. Reproduce the case with synthetic records and check the ownership mapping through an authorized support workflow.

</details>

## What to remember

Authenticate the caller, authorize the action and check the particular resource before returning private data.

## Further reading and practice

[C# lab — jwt auth](../hands-on-labs/csharp/02-jwt-auth/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/security/)
