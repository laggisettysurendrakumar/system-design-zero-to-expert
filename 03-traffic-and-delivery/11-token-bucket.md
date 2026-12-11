# Token Bucket

[Previous lesson](10-rate-limiting.md) · [Module index](README.md) · [Next lesson](12-leaky-bucket.md)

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

## Design tradeoffs and production signals

Choose token bucket when bursts are tolerable and the backend can handle them. Smaller capacity protects latency but can frustrate legitimate bursty clients; a larger capacity saves more idle allowance but may overload a narrow bottleneck. If tokens represent request cost, measure and document the costs, and avoid setting any allowed operation's cost above capacity. Monitor depletion, denials, and downstream latency during bursts.

## Practice

A bucket has capacity 10, is empty, and refills at 3 tokens/s. After two seconds a request costing 7 tokens arrives. Can it proceed?

<details>
<summary>Worked answer</summary>

No. It has 6 tokens. With no other traffic, the seventh token is available about one-third of a second later. The capacity of 10 does not mean the bucket is currently full.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc2697.html)
