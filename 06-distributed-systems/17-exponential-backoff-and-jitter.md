# Exponential Backoff and Jitter

[Previous lesson](16-retries.md) · [Module index](README.md) · [Next lesson](18-deduplication.md)

## What it means

**Exponential backoff** increases the planned wait between retries, often by multiplying it by two up to a cap. **Jitter** adds random variation so callers that failed together do not all try again at exactly the same time.

## Why it matters

When a dependency slows down, synchronized retries create waves of demand. Spreading and reducing attempts gives the dependency time to recover and protects requests that might otherwise succeed.

## Everyday analogy

A crowded box office asks visitors to return later, but sending every visitor back at the same minute recreates the rush. Staggered return times spread arrivals. A visit after closing time is still unhelpful, like a retry past its deadline.

## Follow a booking request

1. Begin with one bounded reservation attempt. On an eligible transient failure, compute an increasing delay within the remaining deadline.
2. For full jitter, choose a random wait between zero and the current capped delay, subject to any applicable server retry hint or policy.
3. Stop when the operation succeeds, the outcome is known, the attempt budget expires, or the client is no longer waiting.
4. Reuse the original attempt identity for uncertain writes. Backoff changes timing, not whether a retry is safe.

## Worked example

With base delay 100 ms and a 400 ms cap, retry ceilings might be 100, 200, 400, 400 ms. With full jitter, each wait is sampled within its own ceiling. A request with only 150 ms left cannot blindly wait for a randomly chosen 350 ms delay and still meet its deadline.

## Design tradeoffs and production signals

Choose delays from user deadlines and expected recovery, not one universal default. A tightly capped policy can still overwhelm a dependency at very high caller count; use admission control and retry budgets. Measure retry arrival distribution, latency, success after retry, and the percentage of traffic that consists of retries.

## Practice

Why isn't exponential backoff by itself enough for 1,000 clients that all fail at once?

<details>
<summary>Worked answer</summary>

Identical clients using identical delays still synchronize their later attempts. Jitter spreads them out, and a shared retry pressure limit may still be necessary.

</details>

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
