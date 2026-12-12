# Backup and recovery

[Previous lesson](23-query-optimization.md) · [Module index](README.md) · [Next module](../05-caching/README.md)

**Before you start.** Know the difference between a saved snapshot and later changes.

**Learning objective.** Calculate recoverable history and test whether restoration meets the outage budget.

## What it means

A **backup** is a recoverable copy of data stored separately from normal operation. **Recovery** is the process of restoring a usable, trustworthy service. **Recovery point objective (RPO)** is the maximum data loss you plan to tolerate, measured in time. **Recovery time objective (RTO)** is the target time to restore service.

## Why it matters

Replicas can quickly copy an accidental deletion. Backups protect against a different category of failure, including mistakes recognized later. A backup is useful only if you can restore it and verify the business state within your needs.

## Everyday analogy

A photographer stores editable originals separately from the working laptop. If a folder is accidentally deleted, a mirror might mirror the deletion, while yesterday's copy still exists. An older copy protects history but won't automatically contain today's work.

## Follow a booking request

1. Back up the booking database and retain the recovery logs required for point-in-time recovery, which reconstructs the database at a chosen moment.
2. Restore to an isolated location first. Verify keys, database version, object references, and the availability of all needed log archives before claiming the backup works.
3. Compare seat ownership, payments and receipts against independent records. Decide how to replay valid operations after the recovery point without duplicating them.
4. Cut over deliberately, or restore just the affected records if that is the safer verified path. Keep audit evidence and track what could not be recovered.

## Worked example

A deletion happens at 10:05 and you restore to 10:04:55. A fast restore protects data up to that point, but valid bookings made after it still need reconciliation before customers are told their bookings are intact. If your objective was no more than a minute of recoverable loss, a once-nightly backup without recoverable logs cannot meet it.

## Decision walkthrough — Restore isolated copy

At noon an operator deletes valid cinema bookings. A replica immediately copies the deletion. Restore the morning snapshot into an isolated environment and replay continuous logs up to just before the mistake. Verify booking IDs against receipts. Preserve later legitimate sales separately and reconcile them before switching traffic. A fast restore that overwrites those sales would cause a second incident.

```mermaid
flowchart TD
  A["Restore isolated copy"] --> B{"Log chain complete?"}
  B -->|Yes| C["Replay to safe point"]
  B -->|No| D["Locate missing segment"]
  D --> E{"Gap repaired?"}
  E -->|Yes| C
  E -->|No| F["Declare recovery limit"]
```

**A second domain.** A design studio backs up images nightly. A 16:00 failure after a midnight copy can lose 16 hours of work. More frequent copies reduce exposure only if they are readable and independent of the failure.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
available = {1,2,3,5,6}
position = 0
while position + 1 in available:
    position += 1
print(position, max(available))
```

Expected output

```text
3 6
```

Segment 6 exists but continuous replay stops at 3. Add 4 and replay reaches 6. The replication lab shows a standby catching up. It does not demonstrate recovering after the source history is destroyed.

## Design tradeoffs and production signals

Choose retention and protection by realistic damage scenarios. Keep backup access separate and tightly scoped. Verify restore speed with representative data, including index rebuilding and object dependencies. Track time since the last successful backup, archive gaps, restore drill time, achieved recovery point, and business checks. RPO/RTO are objectives, not proof of a result.

## Practice

The backup report is green, but during a drill the decryption key is missing. Have you met the recovery objective?

<details>
<summary>Worked answer</summary>

No. A successful copy is not a successful restore. Recover the key through approved procedures, include key access in future drills, and measure RTO only when the recovered service actually passes its usability and data checks.

</details>

## Interview scenario

A 120 GB restore runs at 100 MB/s. Replay needs 12 minutes and checks need 8. Can you meet 30 minutes?

<details>
<summary>Worked answer</summary>

Using decimal units, transfer takes 1,200 seconds or 20 minutes. Sequential recovery totals 40 minutes before cutover. Test faster restores or a newer base snapshot and repeat the drill.

</details>

## What to remember

Measure recovery with a restore drill and verify business records before reopening writes.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.postgresql.org/docs/current/backup.html)
