# Token Bucket

[Previous lesson](10-rate-limiting.md) · [Module index](README.md) · [Next lesson](12-leaky-bucket.md)

**Before you start.** Multiply elapsed seconds by a rate.

**Learning objective.** Distinguish a burst allowance from sustainable throughput and calculate the next eligible time.

## What it means

A **token bucket** is a budget that fills at a fixed rate up to a maximum size. An incoming request spends a token or a stated number of tokens. If there are not enough tokens, the request must wait or be rejected according to the policy.

## Why it matters

Token buckets let short bursts through while limiting sustained demand. You can choose a burst size separately from the long-run rate, which helps when humans naturally click several times in a row.

## Everyday analogy

Picture a bowl that receives two coins each second and can hold five. You spend a coin to enter. A full bowl permits five people to enter together, but it can't keep up with five every second. The coins represent admissions, not CPU time.

## Follow a booking request

1. Give each customer a bucket with capacity five, refill two tokens/s, and set a hold attempt's cost to one token.
2. On arrival, calculate elapsed time since the last update, add elapsed time × refill rate, and clamp at capacity.
3. Refill and spend atomically so simultaneous attempts cannot spend the same token. A denied attempt does not spend a token in this example.
4. Store the timestamp and balance together. Use a consistent time source for shared enforcement and clamp negative elapsed time rather than minting or removing tokens on clock jumps.

## Worked example

Start full at t = 0. Five holds immediately empty the bucket. Half a second later there is one token, enough for one hold. If no requests arrive for ten seconds, the bucket returns to five, not twenty. A separate global bucket can stop many customers from each taking their permitted burst simultaneously.

## How soon can a customer retry?

The sixth seat hold arrives 250 ms after the first five. The customer has earned half a token. Keep that fraction even though a purchase needs a whole token. The missing half takes another 250 ms at two tokens per second. If the server rounds down the balance and resets the timestamp on every rejected attempt, a customer polling every quarter second could wait forever.

Over a ten-second interval including both endpoints, a full bucket can pay for at most 5 + 2 × 10 = 25 unit attempts. That upper bound requires spending early enough to make room for replenishment. A customer who waits until the last instant can spend only five. For 1,000 customers returning together, plan for as many as 5,000 immediate attempts or enforce a shared ceiling.

**Photo processing.** A thumbnail costs one credit and a large print costs four. With the same bucket, a print followed by a thumbnail empties it. The next print needs two seconds of refill. If a new format costs six, waiting will never help. Detect impossible costs before returning a retry time.

```mermaid
flowchart TD
A[Read balance and time] --> B[Refill up to capacity]
B --> C{Cost fits capacity?}
C -->|No| D[Reject impossible cost]
C -->|Yes| E{Enough credit now?}
E -->|Yes| F[Save reduced balance]
E -->|No| G[Save fraction and estimate wait]
```

## Experiment — Watch a rejected attempt preserve credit

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
balance, last = 5, 0
for ms, cost in [(0, 5), (250, 1), (500, 1), (10500, 1)]:
    balance = min(5, balance + (ms - last) / 500)
    last = ms
    allowed = balance >= cost
    if allowed:
        balance -= cost
    print(ms, allowed, balance)
```

Expected output

```text
0 True 0
250 False 0.5
500 True 0.0
10500 True 4
```

The first row combines five simultaneous admissions. The final balance proves that idle time beyond capacity was discarded. This single-process model assumes ordered timestamps. If shared state disappears during a restart, refilling every customer to maximum can repeat the opening burst. Restore balances or start conservatively and monitor rejections while credit rebuilds.

**[C# lab](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)** — Compare its four admissions per twelve seconds with a bucket of capacity four earning one token every three seconds. Spend four immediately after reset. Which policy admits a fifth at second three?

## Design tradeoffs and production signals

Choose token bucket when bursts are tolerable and the backend can handle them. Smaller capacity protects latency but can frustrate legitimate bursty clients; a larger capacity saves more idle allowance but may overload a narrow bottleneck. If tokens represent request cost, measure and document the costs, and avoid setting any allowed operation's cost above capacity. Monitor depletion, denials, and downstream latency during bursts.

## Practice

A bucket has capacity 10, is empty, and refills at 3 tokens/s. After two seconds a request costing 7 tokens arrives. Can it proceed?

<details>
<summary>Worked answer</summary>

No. It has 6 tokens. With no other traffic, the seventh token is available about one-third of a second later. The capacity of 10 does not mean the bucket is currently full.

</details>

## Interview scenarios

1. An empty bucket earns three tokens per second. When can a two-token request proceed?
2. Two API instances each initialize five credits for the same customer. What happens on failover?

<details>
<summary>Worked answers</summary>

1. Two divided by three gives about 667 ms. Round a millisecond wait upward and recheck on arrival because another request might spend first.
2. The customer can spend five on each before refill. Use one atomic shared balance or partition the allowance explicitly. Sharing adds a network dependency.

</details>

## Key takeaways

Capacity buys immediate work. Refill determines sustained work. Keep fractional credit and test recovery with every bucket empty.

## References

[Primary reading](https://www.rfc-editor.org/rfc/rfc2697.html)
