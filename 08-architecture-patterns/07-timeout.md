# Timeout

[Previous lesson](06-circuit-breaker.md) · [Module index](README.md) · [Next lesson](08-bulkhead.md)

## What it means

A **timeout** limits how long a caller waits for a step. A **deadline** is the time by which the overall request should finish. Timing out changes what the caller will wait for; it may not cancel work already running elsewhere.

## Why it matters

Without a time limit, a slow dependency can occupy threads, connections or user attention indefinitely. A timeout should protect both the request's budget and the dependency, while retaining a way to discover unknown outcomes.

## Everyday analogy

A shopper agrees to hold the line for 30 seconds. Hanging up stops the wait, but the clerk might still be processing what they heard. An outcome check completes the story.

## Follow a booking request

1. Give checkout one end-to-end deadline.
2. Allocate time for connecting, the booking transaction, any optional calls, and a useful reply.
3. Propagate a remaining budget or supported deadline so nested services don't each take the entire window. Cancel unnecessary work where the stack supports it.
4. If a write times out, preserve the attempt identity and recover its result instead of replacing the attempt blindly.

## Worked example

With a 500 ms deadline, 120 ms elapsed, and 50 ms reserved for response overhead, about 330 ms remains for the critical dependency path. Two 250 ms retries do not fit even before backoff. An optional 400 ms service must not extend the whole deadline.

## Design tradeoffs and production signals

Choose timeouts from observed latency, user tolerance and the cost of holding resources. Too short can create retries and wasted work; too long can hide overload until pools run out. Compare timeout rate, remote work after cancellation and deadline budget by dependency.

## Practice

A speed test shows 90% of calls finish within 100 ms. Should checkout set every dependency timeout to 100 ms?

<details>
<summary>Worked answer</summary>

Not from that metric alone. That would omit the rest of the distribution and trade slower but successful calls for timeouts. Use user deadlines, tail latency and failure behavior to choose each budget.

</details>

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
