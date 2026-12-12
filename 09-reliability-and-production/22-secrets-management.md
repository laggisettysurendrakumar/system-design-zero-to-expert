# Secrets Management

[Previous lesson](21-security.md) · [Module index](README.md) · [Next lesson](23-least-privilege.md)

**Before you start.** Distinguish configuration from credentials.

**Learning objective.** Plan a credential transition without embedding sensitive values in releases.

## What it means

A **secret** is sensitive material that grants access or proves identity, such as an API key, password or private signing key. **Secrets management** controls how it is stored, delivered, rotated, revoked and monitored.

## Why it matters

Putting a key in code, logs or old deployment artifacts can leave accessible copies long after teams stop using the key. Proper management limits both who can read it and what it is able to do.

## Everyday analogy

A theater's cash-office key has an owner, a controlled cabinet and a process to replace the lock if it goes missing. Hiding a spare key under the mat is not secure storage.

## Follow a booking request

1. Prefer short-lived workload identities when the destination supports them.
2. Store remaining credentials in an approved secret service and grant retrieval only to the workloads that need them.
3. Deliver them at runtime without printing values or passing them through broadly readable artifacts. Audit reads and store only nonsensitive references in configuration.
4. Test rotation with overlap or another safe cutover, and revoke credentials that are no longer used.

## Worked example

A payment key is rotated at noon, but some running instances cache it until restart. Revoking it immediately may break half of checkout. Use overlapping accepted credentials where supported, or deploy and verify the new version with a controlled switchover. Then revoke the old key.

## Decision walkthrough — Review credential transition

The cinema receipt worker needs temporary access to document storage. Prefer a workload identity if supported. Where a credential is required, track only its reference and version in deployment configuration. Make the replacement available, verify a synthetic write, move consumers and retire the old version after confirming adoption. If 19 of 20 workers use the new version, 5% still need attention. A forgotten background job can fail long after the web rollout succeeds.

```mermaid
flowchart TD
  A["Review credential transition"] --> B{"All consumers verified?"}
  B -->|Yes| C["Retire previous version"]
  B -->|No| D["Refresh outstanding consumers"]
  D --> E{"Checks successful?"}
  E -->|Yes| C
  E -->|No| F["Investigate before planned retirement"]
```

**A second domain.** A university transcript exporter runs once per month. A short observation window may miss that client. Test the scheduled identity explicitly and verify access only to its assigned destination. Keep actual credential values out of diagnostics.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
versions = {"api":2,"worker":2,"monthly":1}
print([name for name,v in versions.items() if v!=2])
```

Expected output

```text
['monthly']
```

The values are public version labels. This model never reads a credential. In Lab 21 distinguish application configuration from the identity used by the running workload. Check scheduled tasks separately from replicas.

## Design tradeoffs and production signals

Keep separate identities by environment and service. Limit human access, restrict logs and backups containing sensitive data, and rehearse both routine rotation and emergency revocation. Monitor secret age, failed retrievals, unusual access and dependencies that could not move to short-lived credentials.

## Practice

The team removed a key from the latest Git commit. Is that sufficient when it was already exposed?

<details>
<summary>Worked answer</summary>

No. Older copies may remain. Treat it as compromised, revoke and replace it through the approved process, and assess where it was used. Removing disclosure paths is a separate cleanup.

</details>

## Interview scenario

What changes if a credential may already have been disclosed?

<details>
<summary>Worked answer</summary>

Follow the incident process to revoke or contain affected access promptly, replace the credential, verify legitimate consumers and review authorized audit data. Routine overlap may be inappropriate.

</details>

## What to remember

Know every consumer and verify replacement use without copying sensitive values into code or logs.

## Further reading and practice

[C# lab — kubernetes deployment](../hands-on-labs/csharp/21-kubernetes-deployment/README.md)

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
