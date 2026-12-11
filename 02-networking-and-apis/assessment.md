# Networking design review

A mobile buyer reconnects on a train. The seat map loads, the hold request times out and a later refresh shows two entries for the same hold. Work through the evidence before opening the solutions.

1. A trace reports 18 ms for DNS, 52 ms for connection and TLS, 180 ms for the gateway request and 20 ms for rendering. The gateway span already includes 140 ms of database pool wait. What is the observed sequential duration? Which span deserves investigation first?
2. Choose the evidence that establishes whether the timed-out hold committed. A · TCP acknowledgement. B · Gateway timeout. C · Authoritative lookup by buyer and operation key.
3. The seat map shows price updates only once a minute. Buyers never send updates on this connection. Choose SSE or WebSockets, describe the reconnect contract and identify a measurement that could reveal response buffering.
4. The same hold appears at the bottom of page one and the top of page two. How could you distinguish a duplicate booking from duplicate pagination?
5. A reporting client presents a validly signed access token at checkout. List two independent authorization boundaries to test.

<details>
<summary>Compare your diagnosis</summary>

1. 270 ms. Adding the nested 140 ms twice would overstate duration. Investigate pool wait, transaction hold times and concurrent borrowers.
2. C. Transport receipt and timeout give no definitive commit outcome. The lookup must read a sufficiently current authoritative record.
3. SSE suits one-directional updates. Persist an event position and replay later events or obtain a fresh snapshot after expiry. Compare producer, proxy and browser receipt timestamps for the same event. WebSockets can also work if bidirectional messaging becomes necessary.
4. Compare durable hold identifiers and the database uniqueness invariant. Identical IDs can indicate a page boundary shifted between requests. Distinct IDs for the same active seat require a write-path investigation. Reproduce the first case in the pagination lab.
5. Check that the audience includes checkout and the token carries the required permission. At the resource boundary verify tenant and ownership independently for every write.

</details>

[Networking lessons](README.md)
