# HTTP/1.1, HTTP/2 and HTTP/3

[Previous lesson](04-tls-and-certificate-fundamentals.md) · [Module index](README.md)

**Design question** · Why did a missing image packet delay the seat list?

HTTP keeps the same request semantics across these versions. HTTP/1.1 ordinarily sends one outstanding request per connection in browsers. A client can use several connections for parallel work. HTTP/2 interleaves frames tagged with stream identifiers over one TCP connection. HTTP/3 maps requests onto QUIC streams over UDP. QUIC provides reliability, congestion control and encryption.

## Follow the request

At 0 ms the server sends image bytes, then seat-list bytes. At 10 ms the client receives the seat-list packet but the earlier image packet is missing. With HTTP/2, TCP waits for the gap before delivering the later bytes. With HTTP/3, a complete seat-list stream may progress while QUIC recovers the image. Shared congestion limits, control streams and header decoding dependencies can still delay it.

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
