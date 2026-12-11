# Distributed Job Scheduler

[Previous case](14-online-banking-system.md) · [Case index](README.md) · [Next case](16-api-gateway.md)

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

## Tradeoffs and production signals

Store schedules and run history separately. Use stable UTC instants plus the user's time-zone rule for recurring interpretation. Avoid claiming exactly-once execution across arbitrary effects. Test time jumps, crash during dispatch and rescheduling while a run is in progress.

## Practice

A daily 02:30 local job is skipped by a DST transition. What should the system do?

<details>
<summary>Worked answer</summary>

Follow a documented policy, such as run at the next valid local time or skip that occurrence. Never infer the choice from machine time alone; preserve occurrence identity and test both gap and repeated-hour cases.

</details>

[Further reading](https://www.rfc-editor.org/rfc/rfc5545.html)
