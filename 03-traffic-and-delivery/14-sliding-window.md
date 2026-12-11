# Sliding Window

[Previous lesson](13-fixed-window.md) · [Module index](README.md) · [Next lesson](15-consistent-hashing.md)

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

## Design tradeoffs and production signals

Use an exact log when policy accuracy matters and the data size is feasible; a counter estimate uses less space when a modest error is tolerable. For an exact log, cap stored entries where the counting policy permits. Write concurrency tests for cross-instance decisions and boundary times. Monitor storage per active key, rejection rates, and errors from the limiter store.

## Practice

Why might a sliding counter reject a customer even when the exact rolling count is below the limit?

<details>
<summary>Worked answer</summary>

The estimate spreads the previous window's requests uniformly. If the actual requests came early and already fell out of the rolling window, the estimate overcounts them. Choose an exact log when that false rejection matters.

</details>

[Primary reading](https://redis.io/docs/latest/commands/zadd/)
