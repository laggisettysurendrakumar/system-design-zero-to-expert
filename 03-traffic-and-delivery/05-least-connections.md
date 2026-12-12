# Least Connections

[Previous lesson](04-weighted-round-robin.md) · [Module index](README.md) · [Next lesson](06-ip-hashing.md)

**Learning objective.** Predict where a new session lands and identify when connection counts mislead.

**Before you start.** Recall how several HTTP streams can share a connection.

## What it means

**Least connections** sends a new assignment to the eligible backend with the fewest active connections, optionally taking configured weights into account. A connection is an ongoing network conversation. The exact meaning of an active connection depends on the balancer.

## Why it matters

Some connections end quickly while others last minutes. An equal turn-taking rule can leave one backend with many long-lived sessions. Active connections are a useful, inexpensive signal when each session draws roughly similar resources.

## Everyday analogy

A help desk sends the next call to the person with fewer callers currently on hold. That can work better than taking turns. It fails if one caller needs a complex investigation while another only needs opening hours.

## Follow a booking request

1. Three booking backends carry 12, 5, and 8 active seat-map streaming connections.
2. With equal weights, the next stream goes to the backend with 5 connections.
3. When a stream closes, the balancer's count eventually decreases. Existing live streams are not moved by the policy.
4. Observe connection duration and traffic per stream before assuming that the streams are equally expensive.

## Worked example

A single HTTP/2 connection can carry many concurrent requests. Server A has 3 connections carrying 30 busy streams; server B has 8 connections carrying 8 streams. A connection-only choice may select A even if its active request work is much higher.

## What should count as busy at the cinema?

For long-lived seat updates, a useful counter rises on assignment and falls when the connection closes. Starting with 12, 5 and 8, the next three connections go to B if nobody leaves. Now B and C tie at eight. Specify a tie rule, such as rotating between equally loaded peers. Otherwise the first listed peer can receive every arrival in a lightly used pool.

If each connection reserves 2 MiB of buffers, those first three assignments add 6 MiB on B. Equal counts approximate memory use here. In the earlier HTTP/2 example, A instead carries 30 of 38 active streams, roughly 79%. If streams do comparable work, active requests are a better signal. Check what the proxy actually counts on its upstream side.

**Support calls.** Two agents have six and two active chats. The second is handling two live screen shares while the first waits for replies. Assigning another chat to the second agent may increase response times. Track ongoing screen shares separately and cap them per agent. The extra bookkeeping pays off only if it predicts delays better than a simple count.

```mermaid
flowchart TD
  A[New seat stream] --> B{Ready peers with room?}
  B -->|No| C[Defer reconnect]
  B -->|Yes| D[Find minimum active count]
  D --> E{Tie?}
  E -->|Yes| F[Rotate among tied peers]
  E -->|No| G[Reserve slot]
  F --> G
  G --> H[Release on close or failed setup]
```

## Experiment — Replay arrivals and departures

Predict the output, then save this as `demo.py` and run `python3 demo.py` with Python 3.

```python
active = [12, 5, 8]
for closed in [0, 0, 6, 0]:
    active[0] -= closed
    target = active.index(min(active))
    active[target] += 1
    print("ABC"[target], active)
```

Expected output

```text
B [12, 6, 8]
B [12, 7, 8]
A [7, 7, 8]
A [8, 7, 8]
```

Six sessions on A end before the third arrival. The fourth pick breaks a tie by list order. Change six to zero to see B catch C. In production, reserve the slot as part of choosing a peer where possible. Independent proxies seeing the same stale minimum can all pick the same server.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Find where the lab declares its upstream pool. Explain why short sequential smoke requests cannot distinguish least connections from round robin when every request finishes before the next starts.

## Design tradeoffs and production signals

Use this policy for variable-duration connections where connection count tracks load, such as similar long-lived sessions. For mixed HTTP work, compare in-flight requests, queue depth, and resource use. A new backend starts with a low count and can attract a rush of work before it is warm; use gradual admission if supported. Keep health checks separate from load measurements.

## Practice

Backend A has 2 active connections and 95% CPU; backend B has 5 connections and 30% CPU. Which does plain least connections pick, and what should you check?

<details>
<summary>Worked answer</summary>

It selects A if both targets are eligible and equally weighted. Check whether A's connections carry more streams or more expensive work, and whether a request-aware policy or separate workload pool would be better.

</details>

## Interview scenarios

1. A restarted peer has zero sessions and receives a wave of reconnects. How do you recover?
2. A has 12 connections with a limit of 60 and B has 8 with a limit of 20. Which has more proportional room?

<details>
<summary>Worked answers</summary>

1. Keep it out until ready, start with a small connection cap and raise it as latency stabilizes. Spread client retries with random delays and resume seat updates from a saved sequence or refresh the map.
2. A is 20% occupied and B is 40% occupied. A normalized policy favors A while raw counts favor B. Validate that the limits reflect usable capacity.

</details>

## Key takeaways

Count the resource that stays occupied. Test departures, ties and restarts before trusting a quiet pool.

## References

[Primary reading](https://www.haproxy.com/documentation/haproxy-configuration-manual/latest/)
