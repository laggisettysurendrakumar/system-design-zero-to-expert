# IP Hashing

[Previous lesson](05-least-connections.md) · [Module index](README.md) · [Next lesson](07-reverse-proxy.md)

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

## Design tradeoffs and production signals

Use IP-based affinity only when the workload tolerates imperfect stickiness. Prefer stateless requests or shared session state for correctness. In proxied deployments, derive any client address only from configured trusted proxies; do not trust a caller-supplied header as identity. Check per-backend traffic skew and the routing impact of changing the pool. Don't confuse IP hashing with consistent hashing, a technique intended to limit remapping when membership changes.

## Practice

A backend is removed while customers have in-memory seat holds. Can IP hashing guarantee they keep their holds?

<details>
<summary>Worked answer</summary>

No. A dead or removed backend cannot serve those holds, and its customers may be remapped. Put hold state in a shared durable system with a time limit, then enforce the same booking rules on every backend.

</details>

[Primary reading](https://nginx.org/en/docs/http/ngx_http_upstream_module.html#ip_hash)
