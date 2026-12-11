# RPO and RTO

[Previous lesson](13-disaster-recovery.md) · [Module index](README.md) · [Next lesson](15-ci-cd.md)

## What it means

The **recovery point objective (RPO)** is how much recent data loss the business plans to tolerate, measured in time. The **recovery time objective (RTO)** is how long the business aims to take to restore the specified service. These are targets, not measurements.

## Why it matters

A company can restore quickly but from old data, or restore almost all data but too slowly. The two targets help choose backup frequency, replication, staffing and recovery rehearsals.

## Everyday analogy

If a cinema ledger vanishes at noon, RPO asks how far back the replacement may be missing entries; RTO asks how long customers can wait for bookings to resume.

## Follow a booking request

1. Define the affected service and when the outage is considered to begin and end.
2. Choose tolerable data loss for reservations and payments with their owners.
3. Verify restored points using backup or log position, then exercise an end-to-end customer operation.
4. Record achieved recovery point and elapsed restoration time and compare them separately with the targets.

## Worked example

A disaster starts at 10:00. You recover verified records through 09:57 and restore correct booking service at 10:18. Achieved point gap is three minutes and recovery time is 18 minutes. With RPO 1 minute and RTO 30 minutes, the time target passes but the data-loss target does not.

## Design tradeoffs and production signals

Set targets per business capability; browsing and payments may differ. Budget time for detection, authorization, restore, integrity checks and routing. Track actual results in drills and incidents. Reducing RPO can add write or replication cost; shrinking RTO can require reserved capacity.

## Practice

A backup was created at 09:50 and replay logs are complete through 09:59. The failure occurs at 10:00. Is data necessarily lost back to 09:50?

<details>
<summary>Worked answer</summary>

No. A verified restore with those logs may recover through 09:59, about a one-minute gap. Check that the logs are usable and that the recovered service passes integrity tests.

</details>

[Primary reading](https://www.postgresql.org/docs/current/continuous-archiving.html)
