# Exponential Backoff and Jitter

[Previous lesson](16-retries.md) · [Module index](README.md) · [Next lesson](18-deduplication.md)

**Before you start.** Know how to double a delay and apply an upper bound.

**Learning objective.** Spread simultaneous retries while respecting a fixed budget.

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

## Decision walkthrough — Plan retry

Four cinema clients fail at the same instant. If each waits exactly 100 ms, the provider receives four calls together again. For full jitter, choose independent random waits between zero and the current cap. With a 100 ms base and 400 ms maximum, the first four ceilings are 100, 200, 400 and 400 ms. The maximum cumulative wait is 1,100 ms before any request time. Stop when no useful call can fit.

```mermaid
flowchart TD
  A["Plan retry"] --> B{"Budget covers randomized wait and call?"}
  B -->|Yes| C["Schedule bounded call"]
  B -->|No| D["Consult remaining deadline"]
  D --> E{"Shorter safe call possible?"}
  E -->|Yes| C
  E -->|No| F["Stop retrying"]
```

**A second domain.** A fleet of delivery terminals reconnects after a network interruption. Stagger reconnect attempts and cap outstanding sessions. A server-specified minimum delay must still be honored even if a random draw is shorter.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
draws = [0.25,0.75,0.5,0.1]
caps = [min(400,100*2**i) for i in range(4)]
waits = [int(c*d) for c,d in zip(caps,draws)]
print(waits,sum(waits))
```

Expected output

```text
[25, 150, 200, 40] 415
```

The fixed fractions make the exercise repeatable. Production clients need independent draws. Compare these waits with the breaker recovery interval in Lab 16. Backoff alone does not stop repeated failures.

## Design tradeoffs and production signals

Choose delays from user deadlines and expected recovery, not one universal default. A tightly capped policy can still overwhelm a dependency at very high caller count; use admission control and retry budgets. Measure retry arrival distribution, latency, success after retry, and the percentage of traffic that consists of retries.

## Practice

Why isn't exponential backoff by itself enough for 1,000 clients that all fail at once?

<details>
<summary>Worked answer</summary>

Identical clients using identical delays still synchronize their later attempts. Jitter spreads them out, and a shared retry pressure limit may still be necessary.

</details>

## Interview scenario

Is a maximum delay sufficient to bound retries?

<details>
<summary>Worked answer</summary>

No. A client can repeat the capped delay forever. Limit total elapsed time and attempts, respect cancellation and stop on permanent failures.

</details>

## What to remember

Backoff increases spacing. Jitter spreads callers. A deadline bounds the user’s wait.

## Further reading and practice

[C# lab — polly circuit breaker](../hands-on-labs/csharp/16-polly-circuit-breaker/README.md)

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
