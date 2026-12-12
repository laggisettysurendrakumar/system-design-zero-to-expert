# RPO and RTO

[Previous lesson](13-disaster-recovery.md) · [Module index](README.md) · [Next lesson](15-ci-cd.md)

**Before you start.** Read timestamps and calculate durations.

**Learning objective.** Distinguish actual recovery measurements from target limits.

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

## Decision walkthrough — Review recovery

The cinema fails at 10:00. The latest verified state is 09:57 and correct service returns at 10:18. The observed data gap is three minutes and elapsed recovery is eighteen. Against a five-minute recovery point objective and fifteen-minute recovery time objective, the first passes and the second misses by three minutes. At 25 bookings per minute the gap may contain about 75 operations. Check acknowledgments before calling any of them lost.

```mermaid
flowchart TD
  A["Review recovery"] --> B{"Both targets met?"}
  B -->|Yes| C["Document evidence"]
  B -->|No| D["Identify missed target"]
  D --> E{"Repeat drill meets target?"}
  E -->|Yes| C
  E -->|No| F["Revise recovery design"]
```

**A second domain.** A payroll service may require all accepted payslips to survive while allowing hours for restoration. A public status page may need rapid recovery but can rebuild old history later. Set targets for each operation separately.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
gap,elapsed = 3,18
for rpo,rto in [(5,15),(1,30),(5,20)]:
    print((gap<=rpo,elapsed<=rto),end=" ")
```

Expected output

```text
(True, False) (False, True) (True, True)
```

The same incident passes different objectives independently. Lab 10 can reveal replay progress, but measuring recovery time also requires a defined failure start and verified service restoration.

## Design tradeoffs and production signals

Set targets per business capability; browsing and payments may differ. Budget time for detection, authorization, restore, integrity checks and routing. Track actual results in drills and incidents. Reducing RPO can add write or replication cost; shrinking RTO can require reserved capacity.

## Practice

A backup was created at 09:50 and replay logs are complete through 09:59. The failure occurs at 10:00. Is data necessarily lost back to 09:50?

<details>
<summary>Worked answer</summary>

No. A verified restore with those logs may recover through 09:59, about a one-minute gap. Check that the logs are usable and that the recovered service passes integrity tests.

</details>

## Interview scenario

Does a database becoming reachable end the recovery timer?

<details>
<summary>Worked answer</summary>

Only when that is the defined service. For checkout, verify a valid guarded transaction and correct customer response. Record intermediate milestones separately.

</details>

## What to remember

Recovery point measures the tolerated data gap. Recovery time measures how long the promised service may be unavailable.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://www.postgresql.org/docs/current/continuous-archiving.html)
