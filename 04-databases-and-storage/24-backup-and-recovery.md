# Backup and recovery

[Previous lesson](23-query-optimization.md) · [Module index](README.md) · [Next module](../05-caching/README.md)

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

## Design tradeoffs and production signals

Choose retention and protection by realistic damage scenarios. Keep backup access separate and tightly scoped. Verify restore speed with representative data, including index rebuilding and object dependencies. Track time since the last successful backup, archive gaps, restore drill time, achieved recovery point, and business checks. RPO/RTO are objectives, not proof of a result.

## Practice

The backup report is green, but during a drill the decryption key is missing. Have you met the recovery objective?

<details>
<summary>Worked answer</summary>

No. A successful copy is not a successful restore. Recover the key through approved procedures, include key access in future drills, and measure RTO only when the recovered service actually passes its usability and data checks.

</details>

[Primary reading](https://www.postgresql.org/docs/current/backup.html)
