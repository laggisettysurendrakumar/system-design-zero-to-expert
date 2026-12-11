# Distributed Rate Limiter

[Previous case](01-url-shortener.md) · [Case index](README.md) · [Next case](03-chat-and-messaging.md)

## What we are building

A distributed rate limiter decides whether a caller can use a shared service now, even when the caller's requests go to different machines. It protects capacity and fairness; it is not a substitute for identity or authorization.

## Scope and promises

Apply a customer and global policy to hold attempts. Assume 10 API instances, 5,000 incoming checks/s at a launch, up to 200 accepted reservation writes/s, and approximately 10 ms p95 for admission checks in-region. Display-only endpoints have different limits.

## Size the first version

At 5,000 checks/s, each of ten evenly loaded instances sees about 500/s. Independent 200/s global limits would collectively allow up to 2,000/s. Use one shared enforcement strategy, or consciously allocate chunks of a total budget with an explicit overage bound.

## API and stored state

`Admit(subject, operation, cost)` returns allowed or rejected plus optional retry guidance. Store policy version and token state per trusted customer-and-operation key. An atomic update refills and spends tokens. Use HTTP 429 for caller limit violations where appropriate, and a separate response policy for service saturation.

## Follow the request

1. Authenticate the caller and choose a bounded policy key; check anonymous traffic separately.
2. Atomically check and spend customer tokens, and protect the total write budget through a shared global or safely allocated mechanism.
3. Route only admitted work to booking. Preserve the booking deadline and correct retry identity.
4. In multiple regions, explicitly decide whether a limit is regional, globally coordinated or partitioned by budget. A round trip to a distant global counter adds latency.

## Failure and recovery

The limiter store times out. Failing open for all reservation writes can overload the database. Use configured bounded fallbacks, perhaps a small independently enforced local emergency allowance, or fail closed for the expensive operation while preserving cheaper browsing. Test policy-store outages and measure false denials and accepted write rate.

## Tradeoffs and production signals

An exact shared check makes global rules clear but can create one hot state key. Regional token leases trade precision for lower latency and must not double-allocate on failure. Use controlled load and compare partial and total failure modes; preserve independent upstream safety limits even when the limiter reports green.

## Practice

A central service allocates 20 write tokens to each of ten instances per second. Why must a restarting instance not obtain a second allocation for the same window?

<details>
<summary>Worked answer</summary>

Otherwise that instance can raise the total above 200. Track leases by instance/window or transfer only unused allocations safely, and define what happens when membership changes mid-window.

</details>

[Further reading](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
