# Distributed Job Scheduler

[Previous case](14-online-banking-system.md) · [Case index](README.md) · [Next case](16-api-gateway.md)

**Before you start.** Distinguish a schedule from one execution and understand a queue acknowledgment.

**Learning objective.** Recover missed occurrences without repeating completed business effects.

## What we are building

A job scheduler decides when to start work such as generating a daily statement or rebuilding a search index. A distributed scheduler uses more than one worker or coordinator, so it needs a stable identity for each scheduled run.

## Scope and promises

Support one-time and recurring jobs, history and safe retries. Assume 100,000 daily runs, with 30,000 scheduled near midnight. Use an explicit time zone and daylight-saving policy and decide whether missed or overlapping runs should be skipped, combined or processed.

## Size the first version

If 30,000 jobs become eligible in five minutes, intake averages 100/s. If workers complete 60/s, delay grows during the burst. Stagger jobs where permissible and set due-age goals, concurrency limits and priorities.

## API and stored state

`POST /schedules`, `GET /schedules/{id}/runs`, and authorized pause. Store the schedule, time zone, next due time and policy. Store each run under a unique schedule ID and occurrence identity, plus lease, attempt and outcome.

## Follow the request

1. Claim due occurrences through a shared transactional decision and record each run identity.
2. Dispatch jobs durably or use the queue with an outbox. Worker claims have deadlines and identifiable ownership.
3. Make results idempotent or fence expired workers at the effect boundary.
4. Reconcile stuck lease holders and compute the next occurrence under documented DST and overlap rules.

## Failure and recovery

A worker pauses, the run lease expires, and a new worker claims the same job. Both may briefly execute. Prevent duplicate customer-visible effects with durable operation identities or fences, and record which attempt completed. Track oldest due job, repeat effects, lease loss and recovering backlog.

## High-level design (HLD)

A schedule describes when something should happen. A run records one obligation, and an attempt records one worker’s effort to complete it. Separating these lets a dispatcher restart after midnight without inventing a second midnight run. A planner reads due schedules, creates run records and advances the next due time in one transaction. A relay publishes ready run IDs. Workers claim a run for a limited interval, record progress and acknowledge only after the outcome is durable.

```mermaid
flowchart TD
  A["Schedule owner"] --> B["Schedule API and planner"]
  B --> C["Schedule definitions and run history"]
  D["Durable dispatch queue"]
  D --> E["Leased workers"]
  E --> F["Repeat-safe business operation"]
  C -->|Due run IDs| D
  E -->|Record outcome| C
```

## Low-level design (LLD) and data model

Use Schedule(id, localTime, zone, overlapPolicy, nextDueUtc), Run(scheduleId, dueUtc, status, leaseUntil, generation) and Attempt(runId, number, outcome). Enforce uniqueness on schedule and intended UTC occurrence. Compute recurring wall times using the named zone. Document whether a skipped local hour moves forward and whether a repeated hour runs once or twice. Each renewed owner gets a higher generation. A delayed completion must match the current generation. The business destination still needs a stable run ID because rejecting a stale completion cannot unsend an email.

## Cinema walkthrough

1. A cinema schedules a daily occupancy report for midnight in its venue’s time zone. The planner records the intended occurrence even if dispatch starts late.
2. Two workers see the job after a connection failure. Only the active lease holder can mark it complete. Both use the same report key if the first upload outcome is uncertain.
3. After a longer outage, generate each missing settlement report but combine missed dashboard refreshes into one current refresh. The missed-run policy belongs to the job type.

**Compare another domain.** A school schedules one weekly progress digest per class. Parents need the current digest after a brief outage, while the attendance archive needs every missing day. A single catch-up policy would either send obsolete email or lose historical records.

## Cost model and scaling stages

The five-minute burst adds 40 waiting runs per second, leaving 12,000 outstanding. With no further arrivals, 60 workers each completing one job per second need 200 seconds to drain them. At 100,000 daily runs and an illustrative 0.002 units per attempt, the base cost is 200 units per day. A 5% retry overhead adds ten units.

1. **Start.** Use an indexed next-due column and a small worker pool. Measure the oldest eligible run and completion lateness.
2. **Scale.** Distribute planning by schedule ID and reserve capacity for deadlines. Stagger jobs that have flexible start times.
3. **Recover.** Reclaim expired leases, verify prior effects by run ID and replay only the occurrences selected by the catch-up policy.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
runs = {}
for due,attempt in [(60,1),(60,2),(120,1)]:
    key = ("report",due)
    runs.setdefault(key,attempt)
print(len(runs),sorted(runs))
```

Expected output

```text
2 [('report', 60), ('report', 120)]
```

The second attempt at minute 60 reuses the existing occurrence. Add another schedule name at minute 60 to see why time alone is insufficient. Lab 12 demonstrates redelivery. Locate where a durable run lookup would precede the worker’s action.

## Tradeoffs and production signals

Store schedules and run history separately. Use stable UTC instants plus the user's time-zone rule for recurring interpretation. Avoid claiming exactly-once execution across arbitrary effects. Test time jumps, crash during dispatch and rescheduling while a run is in progress.

## Practice

A daily 02:30 local job is skipped by a DST transition. What should the system do?

<details>
<summary>Worked answer</summary>

Follow a documented policy, such as run at the next valid local time or skip that occurrence. Never infer the choice from machine time alone; preserve occurrence identity and test both gap and repeated-hour cases.

</details>

## Interview scenario

What if a worker stops after sending a report but before recording success?

<details>
<summary>Worked answer</summary>

Check the destination using the occurrence identity. If it supports duplicate-safe submission, resend under that identity. Otherwise record an uncertain outcome for review. An expired lease establishes permission to take over, not proof the earlier effect failed.

</details>

## What to remember

Schedule occurrences by intended time, track attempts separately and define how each job recovers after a missed window.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Further reading](https://www.rfc-editor.org/rfc/rfc5545.html)
