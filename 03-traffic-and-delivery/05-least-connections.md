# Least Connections

[Previous lesson](04-weighted-round-robin.md) · [Module index](README.md) · [Next lesson](06-ip-hashing.md)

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

## Design tradeoffs and production signals

Use this policy for variable-duration connections where connection count tracks load, such as similar long-lived sessions. For mixed HTTP work, compare in-flight requests, queue depth, and resource use. A new backend starts with a low count and can attract a rush of work before it is warm; use gradual admission if supported. Keep health checks separate from load measurements.

## Practice

Backend A has 2 active connections and 95% CPU; backend B has 5 connections and 30% CPU. Which does plain least connections pick, and what should you check?

<details>
<summary>Worked answer</summary>

It selects A if both targets are eligible and equally weighted. Check whether A's connections carry more streams or more expensive work, and whether a request-aware policy or separate workload pool would be better.

</details>

[Primary reading](https://www.haproxy.com/documentation/haproxy-configuration-manual/latest/)
