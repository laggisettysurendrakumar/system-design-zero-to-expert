# Secrets Management

[Previous lesson](21-security.md) · [Module index](README.md) · [Next lesson](23-least-privilege.md)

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

## Design tradeoffs and production signals

Keep separate identities by environment and service. Limit human access, restrict logs and backups containing sensitive data, and rehearse both routine rotation and emergency revocation. Monitor secret age, failed retrievals, unusual access and dependencies that could not move to short-lived credentials.

## Practice

The team removed a key from the latest Git commit. Is that sufficient when it was already exposed?

<details>
<summary>Worked answer</summary>

No. Older copies may remain. Treat it as compromised, revoke and replace it through the approved process, and assess where it was used. Removing disclosure paths is a separate cleanup.

</details>

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
