# Fixed Window

[Previous lesson](12-leaky-bucket.md) · [Module index](README.md) · [Next lesson](14-sliding-window.md)

**Before you start.** Understand whole-number division and elapsed seconds.

**Learning objective.** Find the correct counter key and expose a burst across a reset boundary.

## What it means

A **fixed-window limiter** counts requests in predetermined intervals, such as the minute from 10:00:00 through 10:00:59. When the next interval starts, that interval has a new counter.

## Why it matters

It is easy to explain, cheap to store, and useful when occasional edge bursts do not harm the system. The tradeoff is that a single elapsed minute can overlap two fixed windows.

## Everyday analogy

A shop stamps up to ten receipts per clock hour on each page of a logbook. It turns the page at 11:00. A person who shows up just before and just after the page turn may get many stamps in a short time.

## Follow a booking request

1. Compute the window ID from the current time and window length. Use the customer, route, and window ID as the counter key.
2. Increment and decide in one atomic operation; don't read and later write the counter in separate steps. Set expiry so old window keys disappear.
3. Use the same clock and key rules across instances when the limit must be shared. Choose and document whether rejected attempts increase the counter.
4. Return a retry hint based on the next boundary, and let clients add some variation to retry times to avoid a synchronized surge.

## Worked example

With 100 allowed per calendar minute, a caller can send 100 at 10:00:59 and another 100 at 10:01:00. Neither counter has exceeded its limit, yet 200 attempts arrived within about one second. This is expected behavior, not a race condition.

## What exactly resets at the minute?

Imagine a customer first visits at 10:00:59. A calendar-minute policy gives them only one second to use that minute’s allowance. A policy starting a personal minute on first use instead resets at 10:01:59. Both use counters, but the customer receives a different retry time. Publish the boundary rule alongside the limit.

If the cinema admits 200 holds around the reset and can complete only 120 in the next second, at least 80 remain after that second assuming all arrived at its start and no other work. A smaller window reduces the size of the possible burst if you also scale the allowance. Ten per six seconds preserves the average of 100 per minute while denying a legitimate group of 30 arriving together.

**Library downloads.** A school allows three archive downloads per student per calendar day. Two at 23:59 and three at midnight satisfy that policy. If the licensing agreement says any 24 hours, the same implementation breaks the agreement. Agree on the time zone and test the actual wording with examples.

```mermaid
flowchart TD
A[Read shared time] --> B[Derive period ID]
B --> C{Counter exists?}
C -->|No| D[Initialize with cleanup expiry]
C -->|Yes| E[Increment atomically]
D --> E
E --> F{Within allowance?}
F -->|Yes| G[Admit]
F -->|No| H[Report next boundary]
```

## Experiment — Cross the boundary by one millisecond

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
counts = {}
for ms in [59998, 59999, 59999, 60000, 60001]:
    period = ms // 60000
    counts[period] = counts.get(period, 0) + 1
    print(ms, period, counts[period] <= 2)
```

Expected output

```text
59998 0 True
59999 0 True
59999 0 False
60000 1 True
60001 1 True
```

Four calls succeed across three milliseconds of elapsed time. The rejected call increments the old counter but cannot move the reset. In a shared store, make creation, increment and initial expiry one operation. If expiry fails, old period keys can accumulate. Repair their cleanup without deleting the live counter.

**[C# lab](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)** — Trace the twelve-second window across both Redis-backed instances. Check how the lab picks its reset time before assuming that its window starts on a calendar boundary.

## Design tradeoffs and production signals

Use fixed windows for simple quotas or when a second mechanism caps instantaneous overload. If a database cannot withstand boundary bursts, consider a rolling window or a token bucket with explicit burst size. Watch request and rejection counts at finer resolution than the window, and expire old counters safely; incorrect expiry can create unbounded key growth.

## Practice

A limit is 20 requests per minute. A client sends 20 in the last second of minute A. May it send 20 in the first second of minute B?

<details>
<summary>Worked answer</summary>

Yes, with a normal fixed window. Both minutes are within the quota. If the requirement is at most 20 in any rolling minute, this algorithm does not enforce that requirement.

</details>

## Interview scenarios

1. A request is denied at 59,750 ms in a minute. What delay remains?
2. Only one API replica admits early. What would you log?

<details>
<summary>Worked answers</summary>

1. The next boundary is 60,000 ms, so 250 ms remain. A whole-second delay rounded upward is one second. Add a little client variation to spread retries.
2. Compare its timestamp, derived period ID and route key with another replica for the same synthetic customer. Even atomic counters disagree when the replicas select different keys. Use a common time source.

</details>

## Key takeaways

Write down the time origin and test both sides of a reset. Expiry cleans memory while the period ID selects the current allowance.

## References

[Primary reading](https://redis.io/docs/latest/commands/incr/)
