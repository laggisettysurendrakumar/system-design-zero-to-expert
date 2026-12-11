# HTTP/1.1, HTTP/2 and HTTP/3

[Previous lesson](04-tls-and-certificate-fundamentals.md) · [Module index](README.md)

## What it means

**HTTP/1.1, HTTP/2 and HTTP/3** are versions of the same request-and-response protocol. Their main difference here is how messages travel. Browsers commonly use one outstanding request at a time per HTTP/1.1 connection. HTTP/2 splits messages into small frames and interleaves several logical streams on one TCP connection. HTTP/3 uses QUIC, a secure transport built on UDP that delivers data independently across streams.

## Why it matters

A page often needs many responses before it is usable. How those responses share a connection determines whether a slow transfer or a lost packet delays unrelated work. Knowing the negotiated version helps explain time spent waiting even when the server processed each request quickly.

## Apply the concept

**Why did a missing image packet delay the seat list?**

At 0 ms the server sends image bytes, then seat-list bytes. At 10 ms the client receives the seat-list packet but the earlier image packet is missing. With HTTP/2, TCP waits for the gap before delivering the later bytes. With HTTP/3, a complete seat-list stream may progress while QUIC recovers the image. Shared congestion limits, control streams and header decoding dependencies can still delay it.

## A timetable, a route map and a slow link

One screen needs a small timetable and a much larger route map. HTTP/1.1 can reuse a connection for sequential requests. A browser may open another connection for parallel work. HTTP/2 labels pieces of each response so it can interleave them on one TCP connection. HTTP/3 carries independent request streams over QUIC.

Imagine the timetable bytes are fully available and one packet containing only map bytes is lost. Whether the timetable can finish depends on what its transport is waiting for. Under HTTP/2 a gap in the underlying TCP byte stream can hold back later frames. Under HTTP/3 the timetable stream can finish if it has every dependency it needs. A full network link can still slow both transfers.

**Make a prediction.** Design a fair comparison between two protocol versions on this screen.

<details>
<summary>Compare your reasoning</summary>

Keep the resources, cache state, server, connection reuse and network profile comparable. Record the protocol actually negotiated and repeat trials with and without packet loss. Compare time until the timetable renders as well as completion of the map.

</details>

## Practice

Draw both timelines assuming recovery at 45 ms. Which wait can HTTP/3 remove?

<details>
<summary>Worked answer</summary>

The 35 ms wait for missing bytes belonging only to the image. It cannot remove database processing or congestion delay. Measure negotiated protocol and response timings on comparable connections before attributing a difference to transport.

</details>

## Interview follow-up

Would upgrading the gateway change its upstream database latency?

<details>
<summary>Compare your reasoning</summary>

The protocol choice is per hop. Inspect browser-to-gateway and gateway-to-service timings separately.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9113) · [HTTP/3 specification](https://www.rfc-editor.org/rfc/rfc9114)
