# HTTP and HTTPS

[Previous reading](../02-networking-and-apis/02-tcp-and-udp.md) · [Module](README.md)

## What it means

**HTTP** (Hypertext Transfer Protocol) defines how a client asks a server to do something and how the server reports the outcome. A request contains a method and a target. A response carries a status code and can include data. **HTTPS** uses HTTP over a connection protected by Transport Layer Security (TLS).

## Why it matters

A common message format lets independently written clients and servers communicate. Protecting those messages in transit gives the client a way to verify the server’s identity and keeps intermediaries along the network path from reading or silently changing the exchange.

## Apply the concept

**Where does time go between clicking Reserve and seeing a confirmation?**

Think of a signed delivery envelope. Protecting the trip cannot guarantee that the recipient approves the order.

### Follow a first visit over HTTP/2

1. Resolve the host and open a TCP connection. Negotiate TLS, verify the server identity and agree on HTTP/2.
2. The browser sends a method, path, headers and optional body. A gateway can terminate TLS, apply limits and forward the request over a protected internal connection.
3. The API checks the caller and seat, borrows a database connection from a pool and attempts a conditional write in a transaction. It commits and returns the connection.
4. A successful creation can return 201 with a Location header. A competing reservation may receive 409 Conflict. The browser renders the result.

A GET should be safe to repeat without requesting a state change. POST does not inherently guarantee idempotency. If a response disappears after commit, use a persisted operation key tied to the caller and request content.

### Read a timing trace

Assume sequential stages of 20 ms for lookup, 40 for TCP, 40 for TLS, 40 for request and first response transit, 15 for pool wait, 25 for the database and 10 for application logic. First byte arrives at roughly 190 ms. Reusing a warm connection can remove the first 100 ms. Body transfer and rendering still follow.

```mermaid
flowchart LR
    A["Browser"] --> B["Gateway and booking API"]
    B --> C["Database pool"]
```

## Read one HTTP exchange like a conversation

An expense app sends a request. The method says what operation is requested, the path names the resource, headers describe the message and the body supplies data. This abbreviated exchange omits transport framing so you can focus on meaning.

```http
POST /receipts HTTP/1.1
Host: expenses.example
Content-Type: application/json

{"expenseId":47,"amountMinor":12500,"currency":"INR"}
```

```http
HTTP/1.1 201 Created
Location: /receipts/91
Content-Type: application/json

{"receiptId":91}
```

The client now has an address for a new receipt. HTTPS protects those messages in transit. The service still needs to decide whether this employee can submit against expense 47. If a screen is slow, separate the time spent sending the request, waiting for the first response byte and receiving the rest.

**Make a prediction.** The response body is lost after the server created receipt 91. What does a client retry risk?

<details>
<summary>Compare your reasoning</summary>

A second receipt if each POST creates a new one. Let the client use a stable operation identifier, document its lifetime and reconcile the original result after an uncertain response.

</details>

## Check your reasoning

The pool wait rises to 215 ms while query execution stays at 25 ms. Compute cold first-byte time and propose a measurement.

<details>
<summary>Worked solution</summary>

390 ms. Inspect checked-out connections, transaction duration and waiters. A slow external call inside a transaction can tie up the pool even when SQL is fast.

</details>

## Interview follow-up

Can a 504 gateway timeout prove that a hold failed?

<details>
<summary>Compare your answer</summary>

The gateway stopped waiting. The backend may have committed. Look up the same operation before creating another hold.

</details>

[Further reading · HTTP semantics](https://www.rfc-editor.org/rfc/rfc9110)
