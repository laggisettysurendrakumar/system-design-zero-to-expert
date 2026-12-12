# IP Hashing

[Previous lesson](05-least-connections.md) · [Module index](README.md) · [Next lesson](07-reverse-proxy.md)

**Before you start.** Know that many phones can use one public network address.

**Learning objective.** Predict which users move when a pool changes and decide which state must survive the move.

## What it means

**IP hashing** uses a numerical fingerprint, called a **hash**, of a client's network address to choose a backend. Under an unchanged routing configuration, the same recognized address tends to select the same backend. That repeat routing is a kind of **affinity**.

## Why it matters

It can reduce disruption for an older app that stores temporary session data on one machine. It does not prove the client is the same person, and it can make traffic uneven: many people can share one public address, and one person can acquire a new address.

## Everyday analogy

Imagine assigning all households on the same street to one service counter. Returning customers often come back to the same counter, but an apartment building can overwhelm it. In the network, the shared address can belong to a carrier, office, or proxy rather than the actual customer.

## Follow a booking request

1. A customer opens a seat map and the balancer chooses backend B from the recognized source address.
2. A later request from the same address is usually sent to B if the pool and rule have not changed.
3. The customer's phone switches from Wi-Fi to cellular and gets a different public address. The next request may go to A.
4. If the hold exists only in B's memory, A cannot find it. Keep the authoritative hold in shared storage with an expiry and make the booking operation safe to retry.

## Worked example

A company's 500 employees appear to the balancer as one public IP because their network shares addresses. If all visit at once, the hash may send them to one server. A well-distributed hash over many addresses cannot split traffic that has the very same routing key.

## How much work can one address concentrate?

Suppose the 500 employees each refresh once in the same second. Another 300 requests arrive evenly across three servers. B receives 500 + 100 = 600 requests while A and C see 100 each. At 350 requests per second per server, the pool has 1,050 slots per second for only 800 arrivals. B still has 250 requests beyond its one-second capacity. Check traffic by target alongside the share from the busiest address before buying another worker.

If the cinema keeps decoded posters locally, returning to B saves work. If B disappears, another worker can decode the poster again. Losing a paid reservation has a different consequence. Store the hold ID, owner, show, seat and expiry together. After a move, verify ownership and expiry before showing the hold. If storage is unavailable, show an unresolved status and check again before taking payment.

**School results portal.** Hundreds of students in one computer lab may share a public address through network address translation, which lets many devices use one external address. A stable student identifier after sign-in spreads lookups more finely. The cost is that routing now needs application information. For a stateless results service, simply rotating requests may be cheaper.

```mermaid
flowchart TD
  A[Observed address] --> B[Compute preferred server]
  B --> C{Ready?}
  C -->|Yes| D[Preferred server]
  C -->|No| E[Healthy fallback]
  D --> F[Read shared hold]
  E --> F
  F --> G{Owned and unexpired?}
  G -->|Yes| H[Resume checkout]
  G -->|No| I[Request a new selection]
```

## Experiment — Move from three servers to four

Predict the output, then save this as `demo.py` and run `python3 demo.py`.

```python
keys = list(range(12))
def route(k, size):
    return k % size
for size in [3, 4]:
    print([route(k, size) for k in keys])
print(sum(route(k, 3) != route(k, 4) for k in keys))
```

Expected output

```text
[0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2]
[0, 1, 2, 3, 0, 1, 2, 3, 0, 1, 2, 3]
9
```

The integers stand for already hashed addresses. The remainder selects a server index. Only keys 0, 1 and 2 stay put. This is a toy modulo rule. Actual implementations differ. Replace the keys with twelve copies of 5 and all twelve move together from index 2 to 1. Consistent hashing can reduce movement across distinct keys, but one hot key still moves as a unit.

**[C# lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)** — Find the backend IDs and the step that stops B. Predict how a test expecting both IDs would behave if every call came from a single address under strict affinity.

## Design tradeoffs and production signals

Use IP-based affinity only when the workload tolerates imperfect stickiness. Prefer stateless requests or shared session state for correctness. In proxied deployments, derive any client address only from configured trusted proxies; do not trust a caller-supplied header as identity. Check per-backend traffic skew and the routing impact of changing the pool. Don't confuse IP hashing with consistent hashing, a technique intended to limit remapping when membership changes.

## Practice

A backend is removed while customers have in-memory seat holds. Can IP hashing guarantee they keep their holds?

<details>
<summary>Worked answer</summary>

No. A dead or removed backend cannot serve those holds, and its customers may be remapped. Put hold state in a shared durable system with a time limit, then enforce the same booking rules on every backend.

</details>

## Interview scenarios

1. If each employee refreshes twice in that second, how many requests reach B above capacity?
2. Customers lose carts immediately after a scale-out. How would you distinguish expired carts from remapping?

<details>
<summary>Worked answers</summary>

1. B gets 1,000 employee requests plus 100 others. Subtract 350 to get 750 excess requests. A queue can absorb a brief spike only if the wait is acceptable.
2. Trace the same cart ID before and after expansion. Compare the chosen target and stored expiry. A valid cart found only on the old target points to local state. Move the authoritative record to shared storage before relying on affinity again.

</details>

## Key takeaways

Affinity can improve locality. Test one shared address and one changing address, and keep business state recoverable in both cases.

## References

[Primary reading](https://nginx.org/en/docs/http/ngx_http_upstream_module.html#ip_hash)
