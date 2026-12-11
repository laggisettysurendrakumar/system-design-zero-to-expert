# Round Robin

[Previous lesson](02-layer-4-vs-layer-7.md) · [Module index](README.md) · [Next lesson](04-weighted-round-robin.md)

## What it means

**Round robin** sends each new unit of work to the next eligible backend on a repeating list. With three backends, a simple sequence is A, B, C, A, B, C. The unit is often an HTTP request or a new connection, depending on the balancer.

## Why it matters

It's a predictable starting point when machines are alike and work is similar. It spreads assignments without having to collect a measurement of how busy every backend is.

## Everyday analogy

Three identical checkout counters take turns receiving the next shopper. Counting shoppers is useful if baskets are similar. A shopper with a full trolley may take much longer than a shopper holding one item.

## Follow a booking request

1. The booking balancer starts with an eligible pool of A, B, and C.
2. Six incoming seat-map requests go A, B, C, A, B, C.
3. If B stops accepting traffic, the eligible pool becomes A and C. New assignments cycle between those two. What happens to B's in-flight requests depends on the failure and draining policy.
4. Separate proxies can each maintain their own rotation. Expect approximate balance over time, not one perfect global order.

## Worked example

If A, B, and C receive 30 requests each, the counts look equal. But if A gets ten 500 ms report requests and twenty 10 ms catalog requests, A receives 5,200 ms of service work versus 300 ms for a peer receiving 30 catalog requests. Those totals measure assigned work, not wall time when requests can run concurrently.

## Design tradeoffs and production signals

Use round robin for comparable targets and broadly similar request costs. Split heavy routes into their own pool or consider a load-aware policy if the spread in work is large. Watch individual backend queue depth, time in service, and response-time percentiles. Equal request counts do not imply equal resource use, especially when the unit is a long-lived connection.

## Practice

Two equal backends handle one request at a time. A has just started a two-second report; B is idle. The rotation says the next request goes to A. What happens, and what decision could help?

<details>
<summary>Worked answer</summary>

A queues the new request even though B is free. A policy aware of outstanding work could send it to B. If reports compete for the same database workers regardless of where they land, isolating or limiting reports can also be necessary.

</details>

[Primary reading](https://nginx.org/en/docs/http/load_balancing.html)
