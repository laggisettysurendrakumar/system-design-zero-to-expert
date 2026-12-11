# Fixed Window

[Previous lesson](12-leaky-bucket.md) · [Module index](README.md) · [Next lesson](14-sliding-window.md)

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

## Design tradeoffs and production signals

Use fixed windows for simple quotas or when a second mechanism caps instantaneous overload. If a database cannot withstand boundary bursts, consider a rolling window or a token bucket with explicit burst size. Watch request and rejection counts at finer resolution than the window, and expire old counters safely; incorrect expiry can create unbounded key growth.

## Practice

A limit is 20 requests per minute. A client sends 20 in the last second of minute A. May it send 20 in the first second of minute B?

<details>
<summary>Worked answer</summary>

Yes, with a normal fixed window. Both minutes are within the quota. If the requirement is at most 20 in any rolling minute, this algorithm does not enforce that requirement.

</details>

[Primary reading](https://redis.io/docs/latest/commands/incr/)
