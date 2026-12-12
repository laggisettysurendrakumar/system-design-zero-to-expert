# HTTP/1.1, HTTP/2 and HTTP/3

[Previous lesson](04-tls-and-certificate-fundamentals.md) · [Module index](README.md)

**Learning goal** · Explain how concurrent HTTP requests share transport resources and predict which response can finish after a lost packet.

**Before you begin** · Review TCP byte ordering and the role of TLS. A stream here is a logical exchange carried inside a connection.

## What it means

**HTTP/1.1, HTTP/2 and HTTP/3** are versions of the same request-and-response protocol. Their main difference here is how messages travel. Browsers commonly use one outstanding request at a time per HTTP/1.1 connection. HTTP/2 splits messages into small frames and interleaves several logical streams on one TCP connection. HTTP/3 uses QUIC, a secure transport built on UDP that delivers data independently across streams.

## Why it matters

A page often needs many responses before it is usable. How those responses share a connection determines whether a slow transfer or a lost packet delays unrelated work. Knowing the negotiated version helps explain time spent waiting even when the server processed each request quickly.

## Apply the concept

**Why did a missing image packet delay the seat list?**

At 0 ms the server sends image bytes, then seat-list bytes. At 10 ms the client receives the seat-list packet but the earlier image packet is missing. With HTTP/2, TCP waits for the gap before delivering the later bytes. With HTTP/3, a complete seat-list stream may progress while QUIC recovers the image. Shared congestion limits, control streams and header decoding dependencies can still delay it.

## Which part of the seat map can render first?

The cinema page requests a poster, a list of available seats and a price summary. Assume connections are already open. A packet containing only early poster data is lost. The seat list arrives at 10 ms, the prices at 18 ms and the missing poster bytes at 45 ms.

1. With separate HTTP/1.1 connections, an independent seat-list connection can progress. Opening extra connections has setup and resource costs.
2. With a shared HTTP/2 connection, TCP supplies one ordered byte stream. If both small responses follow the missing bytes, both wait until 45 ms.
3. With HTTP/3, QUIC can deliver the complete independent streams at 10 and 18 ms. The poster stream still waits for recovery. Assume headers are decodable and there are no other dependencies.

```mermaid
flowchart TD
    P[Lost poster bytes] --> H[Shared HTTP/2 TCP connection]
    H --> W[Later bytes wait until 45 ms]
    P --> Q[HTTP/3 QUIC connection]
    Q --> A[Poster waits until 45 ms]
    Q --> B[Seat list ready at 10 ms]
    Q --> C[Price ready at 18 ms]
```

The **critical path** consists of the dependencies that determine when a user can act. If both the list and prices are required, the earliest usable time falls from 45 ms to max(10, 18) = 18 ms. That saves 27 ms. If the interface insists on showing the poster first, both versions still wait until 45 ms.

A network may prevent establishing QUIC. Keep a working fallback and record which protocol was negotiated for each measured connection. Compare cold and warm visits separately. Shared bandwidth, application ordering and delays at the origin can dominate the transport effect.

## Try it yourself · Change the rendering dependency

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline and uses only the standard library.

```python
arrivals = {"poster": 45, "seats": 10, "prices": 18}

def ready(required, shared_gap):
    latest = max(arrivals[item] for item in required)
    return max(latest, 45) if shared_gap else latest

checkout = ["seats", "prices"]
print(ready(checkout, True), ready(checkout, False))
checkout.append("poster")
print(ready(checkout, True), ready(checkout, False))
assert ready(checkout, False) == 45
```

<details>
<summary>Expected output and what to change</summary>

```text
45 18
45 45
```

The first row models checkout without the poster. The second makes it mandatory. Set the price arrival to 60 ms. Both designs now wait for prices. This model isolates one transport gap under fixed arrival times and cannot predict a real-world speedup.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/04-reverse-proxy/README.md).** Trace the two HTTP hops separately. Write down where you would record the negotiated protocol on each hop. The local demo exercises forwarding and failure handling, while the timing experiment above models protocol differences.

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

## Design review

**A team reports 35 ms saved on the seat list. Can it claim the same gain for checkout?**

<details>
<summary>Worked answer</summary>

No. Checkout also needs the price at 18 ms. The modeled gain is 27 ms. Measure the moment the buyer can actually select a seat.

</details>

**Can HTTP/3 prevent all delays from a lost packet?**

<details>
<summary>Worked answer</summary>

A packet can carry frames for multiple streams. Those streams may all need recovery, and a congestion response can slow the entire connection. Inspect what was lost and which resources depend on it.

</details>

## What to remember

Measure the user action and its dependencies. A transport improvement matters when it removes waiting on the path to that action.

[Next lesson · REST APIs](06-rest-apis.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc9113) · [HTTP/3 specification](https://www.rfc-editor.org/rfc/rfc9114)
