# HTTP and HTTPS

[Previous reading](../02-networking-and-apis/02-tcp-and-udp.md) · [Module](README.md)

**Learning goal** · Read an HTTP exchange, account for time spent on each hop and retry an uncertain reservation safely.

**Before you begin** · Use the previous lesson’s distinction between data delivery and an application result. A gateway is the server that receives requests and forwards them to a backend.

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

## One seat, two attempts, one outcome

1. Mira’s app creates operation key K once for her attempt to hold A1. The app sends a POST containing A1 and uses K as the Idempotency-Key header. The service and client explicitly agree on that header’s meaning.
2. The service checks the buyer’s identity, then records the claim and the outcome for K together. It creates hold H7. A first successful creation can return 201 Created and the address of H7.
3. The phone disconnects before reading the response. The app shows a pending result while it tries to discover the outcome.
4. The app repeats the original request with K. The service checks the buyer and original request details and returns H7 under the replay contract. A second buyer cannot use K to read Mira’s result.

```mermaid
sequenceDiagram
    participant M as Mira
    participant G as Gateway
    participant S as Seat service
    M->>G: POST hold A1 with key K
    G->>S: Forward request
    S->>S: Store H7 and outcome for K
    S-->>G: 201 Created
    G--xM: Response lost
    M->>G: Repeat same request with K
    G->>S: Check operation K
    S-->>M: Original hold H7 via gateway
```

| What the client sees | Reasonable next step | Reason |
| --- | --- | --- |
| 201 with the hold address | Display the hold and expiry | The creation succeeded. |
| 409 with a documented occupied-seat reason | Refresh the seat map | The user needs a different seat. |
| 504 or a disconnected phone | Reconcile using the original key | The operation may have committed. |

Suppose 1,000 buyers submit once and 30 lose the response after commit. If those 30 retry once, the service receives 1,030 attempts for 1,000 intentions. Counting attempts as sales overstates demand by 3%. Track both counts. Preserve replay records for the documented retry window and avoid automatically repeating an uncertain write after that window expires.

## Try it yourself · Distinguish a retry from a new request

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline and uses only the standard library.

```python
outcomes = {}

def hold(buyer, key, seat):
    identity = (buyer, key)
    if identity in outcomes:
        previous, hold_id = outcomes[identity]
        if previous != seat:
            raise ValueError("operation key reused for another seat")
        return hold_id
    hold_id = f"H{len(outcomes) + 1}"
    outcomes[identity] = (seat, hold_id)
    return hold_id

hold("Mira", "K", "A1")  # Simulate losing the reply.
print(hold("Mira", "K", "A1"), len(outcomes))
assert len(outcomes) == 1
```

<details>
<summary>Expected output and what to change</summary>

```text
H1 1
```

Change the second seat to A2 and observe the conflict. The dictionary models replay for a single process. Production code also needs durable atomic writes, ownership checks, expiration and a separate uniqueness rule for competing seat claims.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/01-rest-api/README.md).** Follow the C# example with the same key twice. Compare the hold ID, expiry and response status. Then change the seat while reusing the key.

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

## Design review

**The gateway spent 230 ms handling a request, including 180 ms waiting for the service. Should the dashboard add them?**

<details>
<summary>Worked answer</summary>

The 180 ms is already inside 230 ms. Investigate the other 50 ms using gateway spans. Only add intervals that do not overlap.

</details>

**A client received a 200 response containing an error object. Is that a successful booking?**

<details>
<summary>Worked answer</summary>

Check the operation contract and the resulting state. A transport-level success counter alone can hide business failures. Make status codes, body semantics and monitoring agree.

</details>

## What to remember

A request, a committed change and a response are distinct events. Use the operation identity to tie them together when delivery is uncertain.

[Next lesson · TLS and certificate fundamentals](04-tls-and-certificate-fundamentals.md)

[Further reading · HTTP semantics](https://www.rfc-editor.org/rfc/rfc9110)
