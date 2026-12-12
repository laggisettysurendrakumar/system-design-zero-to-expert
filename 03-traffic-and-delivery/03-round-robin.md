# Round Robin

[Previous lesson](02-layer-4-vs-layer-7.md) · [Module index](README.md) · [Next lesson](04-weighted-round-robin.md)

**Learning objective.** Diagnose a repeating pattern that gives equal turns but unequal work.

**Before you start.** Understand milliseconds and the difference between one request and a connection.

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

## When the cinema schedule repeats

Imagine a reporting dashboard refreshing just before two customers fetch the catalog. If that exact trio repeats, a rotating pointer returns to A for every report. The pointer advances when work is assigned. It has no memory of how long A took to finish. More traffic can repeat the same imbalance indefinitely.

In the 90-request example above, A gets 5,200 / 5,800 or about 90% of the service work. If that work arrives within one second and each worker has a single execution slot, A still owes at least 4.2 seconds of service after that second. Separate expensive reports into a limited pool to protect the catalog. Reserve enough report capacity or the problem simply moves.

**Photo printing.** Two printers alternate a 60-second poster and a 5-second snapshot for six pairs. Both get six jobs. One needs six minutes and the other only half a minute. Dispatching to the next free printer helps when printers can handle either format. A dedicated poster printer is simpler when equipment differs.

```mermaid
flowchart TD
  A[Incoming job] --> B[Read next position]
  B --> C{Target eligible?}
  C -->|No| D{Any untried targets?}
  D -->|Yes| E[Advance pointer]
  E --> C
  D -->|No| F[Return unavailable]
  C -->|Yes| G[Assign and advance]
  G --> H[Measure service time by route]
```

## Experiment — Change only the order of the jobs

Predict the output, then save this as `demo.py` and run `python3 demo.py` with Python 3.

```python
for jobs in [[500, 10, 10] * 3, [500] * 3 + [10] * 6]:
    work = [0, 0, 0]
    for i, duration in enumerate(jobs):
        work[i % 3] += duration
    print(work)
```

Expected output

```text
[1500, 30, 30]
[520, 520, 520]
```

The remainder after division by three selects A, B or C. Each run assigns exactly 1,560 ms. The second order gives each server one report. Real arrival order is rarely under your control. If B fails, skip it for new turns, bound the search to one pass and reintroduce B only after readiness succeeds.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Record the backend IDs from repeated permitted requests. Check whether the test requires strict alternation or simply sees both IDs. Multiple proxy workers can maintain independent positions.

## Design tradeoffs and production signals

Use round robin for comparable targets and broadly similar request costs. Split heavy routes into their own pool or consider a load-aware policy if the spread in work is large. Watch individual backend queue depth, time in service, and response-time percentiles. Equal request counts do not imply equal resource use, especially when the unit is a long-lived connection.

## Practice

Two equal backends handle one request at a time. A has just started a two-second report; B is idle. The rotation says the next request goes to A. What happens, and what decision could help?

<details>
<summary>Worked answer</summary>

A queues the new request even though B is free. A policy aware of outstanding work could send it to B. If reports compete for the same database workers regardless of where they land, isolating or limiting reports can also be necessary.

</details>

## Interview scenarios

1. Starting at A, where do eight turns go if B is removed after turn three and the cycle continues from A?
2. An interviewer shows equal request counts and one hot CPU. How would you test the ordering hypothesis?

<details>
<summary>Worked answers</summary>

1. A, B, C, A, C, A, C, A. A gets four turns, B one and C three. B's earlier job may still finish.
2. Group service times by route and backend. Replay the same mix in shuffled order under controlled load. If the hotspot persists on A, compare worker capacity and background tasks.

</details>

## Key takeaways

Check the distribution of expensive requests separately. A rotating pointer balances turns even when durations differ sharply.

## References

[Primary reading](https://nginx.org/en/docs/http/load_balancing.html)
