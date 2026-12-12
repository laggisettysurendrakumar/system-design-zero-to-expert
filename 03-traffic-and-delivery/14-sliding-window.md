# Sliding Window

[Previous lesson](13-fixed-window.md) · [Module index](README.md) · [Next lesson](15-consistent-hashing.md)

**Before you start.** Read a timestamp and calculate a fraction of a minute.

**Learning objective.** Predict exactly when an old attempt leaves a rolling interval and measure approximation error.

## What it means

A **sliding-window limiter** looks backward from each arrival over a fixed duration, such as the previous 60 seconds. A **sliding log** stores timestamped events for exact counts. A **sliding counter** often estimates the total by combining nearby fixed-window counters.

## Why it matters

There is no universal minute boundary to exploit accidentally, so a rush just before midnight is still visible just after midnight. The tradeoff is more work or memory, especially for exact logs shared across machines.

## Everyday analogy

Instead of starting a new logbook page at 11:00, the clerk looks at receipts from the last hour whenever a new customer arrives. An approximation might estimate how many receipts came late in the previous hour. That estimate can be off when purchases cluster.

## Follow a booking request

1. For a rolling 60-second checkout policy, remove entries at or before `now - 60s` under the chosen boundary rule.
2. Count the remaining admitted attempts. If fewer than the limit, add the new attempt with its timestamp and a distinct identity so simultaneous arrivals are not collapsed.
3. Perform pruning, counting, and insertion atomically per enforcement key. Keep the time source consistent and delete idle keys.
4. If using an approximate counter, combine the current count with the overlapping fraction of the previous window. Test what happens when traffic clusters within that previous window.

## Worked example

At 10:01:15, one quarter of the current calendar minute has passed. If there were 80 attempts in the preceding minute and 20 so far this minute, the approximate count is 20 + 0.75 × 80 = 80. If all previous attempts occurred in that minute's first 10 seconds, then the real rolling count is 20, not 80. The estimate assumes evenly spread previous arrivals.

## Can the estimate fail in both directions?

Keep the cinema’s 80 previous attempts and 20 current attempts. Move all 80 previous attempts into the last ten seconds of that minute. At 10:01:15 all 100 now fall inside the preceding 60 seconds. The estimate remains 80 because neither minute total changed. With a limit of 90 the estimate would allow one more attempt even though the true count already exceeds 90. With the earlier clustered pattern and a limit of 70, it would wrongly deny a customer whose true count is only 20. These are snapshots of offered traffic for comparing policies.

An exact log buys a stronger answer at a memory cost. For 50,000 active customers retaining 100 entries each, five million entries at an illustrative 24 bytes each require 120 MB before indexes and storage overhead. Two counters per customer require just 100,000 counter values. Measure real storage before choosing.

**Conference registrations.** A partner may reserve three places in any ten minutes. Reservations at minutes 0, 4 and 9 fill the allowance. At minute 10 the first leaves, so a new one fits. At minute 11 the second still counts. A calendar reset at minute 10 would have granted three new places.

```mermaid
flowchart TD
A[Read current time] --> B[Remove entries through cutoff]
B --> C{Below limit?}
C -->|Yes| D[Append unique attempt]
D --> E[Admit]
C -->|No| F[Read oldest timestamp]
F --> G[Calculate next expiry]
```

## Experiment — Keep simultaneous attempts distinct

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
log = []
for t in [0, 0, 59, 60, 60, 61]:
    log = [x for x in log if x > t - 60]
    allowed = len(log) < 2
    if allowed:
        log.append(t)
    print(t, allowed, log)
```

Expected output

```text
0 True [0]
0 True [0, 0]
59 False [0, 0]
60 True [60]
60 True [60, 60]
61 False [60, 60]
```

A list preserves equal times. A set of timestamps would merge the first two calls and incorrectly admit the third. If a store requires unique members, use a distinct attempt ID with time as its score. After a storage outage, recover recent admissions before reopening a strict quota. Treat missing history as uncertain until a full window passes.

**[C# lab](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)** — Compare the lab’s four admissions in twelve seconds with an exact rolling log. Put four calls just before the fixed reset and test a fifth just after it.

## Design tradeoffs and production signals

Use an exact log when policy accuracy matters and the data size is feasible; a counter estimate uses less space when a modest error is tolerable. For an exact log, cap stored entries where the counting policy permits. Write concurrency tests for cross-instance decisions and boundary times. Monitor storage per active key, rejection rates, and errors from the limiter store.

## Practice

Why might a sliding counter reject a customer even when the exact rolling count is below the limit?

<details>
<summary>Worked answer</summary>

The estimate spreads the previous window's requests uniformly. If the actual requests came early and already fell out of the rolling window, the estimate overcounts them. Choose an exact log when that false rejection matters.

</details>

## Interview scenarios

1. At second 75 the log holds 16, 30 and 70. When can a fourth attempt enter under a limit of three per minute?
2. A product manager asks for less memory without any mistaken denials or admissions. Are two counters sufficient?

<details>
<summary>Worked answers</summary>

1. At 76 the cutoff reaches 16. That entry drops out, leaving two and making room for one.
2. No. Both clustered histories above look identical to the counters. Retain precise times or negotiate a coarser time resolution and document boundary errors.

</details>

## Key takeaways

Decide which endpoint belongs in the window. Test tied timestamps and clustered arrivals before trading precision for memory.

## References

[Primary reading](https://redis.io/docs/latest/commands/zadd/)
