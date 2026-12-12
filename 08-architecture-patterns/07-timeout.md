# Timeout

[Previous lesson](06-circuit-breaker.md) · [Module index](README.md) · [Next lesson](08-bulkhead.md)

**Before you start.** Add sequential durations and recognize parallel work.

**Learning objective.** Propagate a deadline across calls without granting each hop a new budget.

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

## Decision walkthrough — Start dependent call

Checkout has 900 ms. Routing takes 80 ms and the response needs 70 ms. Two independent checks take 250 and 400 ms. In parallel they consume about 400 ms, leaving 350 ms for a seat claim. Sequential execution leaves only 100 ms. Parallelism increases simultaneous load, so test it under peak demand. If the remaining budget expires after submitting a claim, retain the request ID and look up its outcome. A timeout does not undo a commit.

```mermaid
flowchart TD
  A["Start dependent call"] --> B{"Useful time remains?"}
  B -->|Yes| C["Pass remaining deadline"]
  B -->|No| D["Check existing result"]
  D --> E{"Still enough time for status lookup?"}
  E -->|Yes| C
  E -->|No| F["Return pending or incomplete"]
```

**A second domain.** A travel app needs flight and hotel search results. It can return the completed side with a clear label. It must not claim a package was purchased when only one provider replied.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
budget = 900-80-70
checks = [250,400]
print(budget-sum(checks),budget-max(checks))
```

Expected output

```text
100 350
```

The model assumes independent checks and no scheduling overhead. In Lab 04 identify the proxy hop and decide how much of the end-to-end deadline belongs to the upstream.

## Design tradeoffs and production signals

Choose timeouts from observed latency, user tolerance and the cost of holding resources. Too short can create retries and wasted work; too long can hide overload until pools run out. Compare timeout rate, remote work after cancellation and deadline budget by dependency.

## Practice

A speed test shows 90% of calls finish within 100 ms. Should checkout set every dependency timeout to 100 ms?

<details>
<summary>Worked answer</summary>

Not from that metric alone. That would omit the rest of the distribution and trade slower but successful calls for timeouts. Use user deadlines, tail latency and failure behavior to choose each budget.

</details>

## Interview scenario

Why do workers remain busy after callers time out?

<details>
<summary>Worked answer</summary>

Cancellation may stop waiting locally while remote work continues. Propagate deadlines where supported, cap outstanding operations and reconcile writes that may have completed.

</details>

## What to remember

Subtract elapsed time at each hop. Preserve enough time to return a useful answer.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Primary reading](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
