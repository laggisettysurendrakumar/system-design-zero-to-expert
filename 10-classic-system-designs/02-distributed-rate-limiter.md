# Distributed Rate Limiter

[Previous case](01-url-shortener.md) · [Case index](README.md) · [Next case](03-chat-and-messaging.md)

**Before you start.** Know how a token bucket refills and why separate workers can disagree.

**Learning objective.** Enforce two admission limits without accidentally multiplying the shared allowance.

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

## High-level design (HLD)

The gateway authenticates the caller and resolves the policy version. The limiter computes admission using a shared time source and returns a decision before the booking write. Keep operational statistics off the critical path. A globally strict counter creates coordination cost. If instances receive local grants, deduct them from the central budget at allocation and define when unused grants can safely return.

```mermaid
flowchart TD
  A["Hold request"] --> B["Admission service"]
  B --> C["Atomic quota store"]
  B --> D["Decision counters"]
  D --> E["Metrics collector"]
  E --> F["Rejection dashboard"]
```

## Low-level design (LLD) and data model

Represent a bucket with scope, operation, token balance, last refill and policy version. Refill to the capacity ceiling using nonnegative elapsed time. Under one serialized decision check both customer and service balances before debiting either. This assumes both keys are in one atomic domain. Separate partitions require another design, such as preallocated service tokens with bounded lifetimes. A retry of an admitted purchase still needs a booking key.

## Cinema walkthrough

1. A buyer asks for A12 while four customer tokens and one service token remain. The limiter consumes one from each.
2. A second buyer has personal quota but the shared allowance is empty. Preserve the buyer’s tokens and return a temporary overload response.
3. After refill, retry using the same booking identity. The seat service verifies availability independently of admission.

**Compare another domain.** A document service charges five tokens for a large export and one for a preview. A bucket holding only four tokens can never admit an export. Reject that configuration before release.

## Cost model and scaling stages

At 5,000 checks per second a sustained hour is 18 million decisions. A hypothetical 0.25 units per million decisions gives 4.5 units per hour. Count network hops, storage commands and redundancy separately. If admissions must never exceed 200 in a strict rolling second, a burst-permitting bucket alone is insufficient.

1. **Start.** Use one atomic authority and test simultaneous requests from two instances.
2. **Scale.** Allocate bounded grants when the global key saturates and monitor stranded capacity per instance.
3. **Recover.** During counter loss, cap scarce writes conservatively. Reconcile outstanding grants before restarting a full budget.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
global_left = 2
users = {"A":1,"B":2}
for u in "AABB":
    ok = min(users[u],global_left)>0
    if ok:
        users[u] -= 1
        global_left -= 1
    print(ok,end=" ")
```

Expected output

```text
True False True False
```

The rejected second A spends no global token, leaving one for B. This serial model tests joint admission. Lab 05 supplies actual shared Redis enforcement across two processes. Its fixed-window policy differs from the refill policy here.

## Tradeoffs and production signals

An exact shared check makes global rules clear but can create one hot state key. Regional token leases trade precision for lower latency and must not double-allocate on failure. Use controlled load and compare partial and total failure modes; preserve independent upstream safety limits even when the limiter reports green.

## Practice

A central service allocates 20 write tokens to each of ten instances per second. Why must a restarting instance not obtain a second allocation for the same window?

<details>
<summary>Worked answer</summary>

Otherwise that instance can raise the total above 200. Track leases by instance/window or transfer only unused allocations safely, and define what happens when membership changes mid-window.

</details>

## Interview scenario

Ten workers each hold twenty grants. One goes offline with ten unused. Can the coordinator immediately reissue those ten?

<details>
<summary>Worked answer</summary>

Only after establishing that the worker cannot still spend them. Otherwise the same allowance exists twice. Wait for enforceable expiry or revoke with a checked generation. Accept temporary underuse when the ceiling is strict.

</details>

## What to remember

Name the counting unit, time window and atomic boundary before optimizing the global counter.

## Further reading and practice

[C# lab — distributed rate limiter](../hands-on-labs/csharp/05-distributed-rate-limiter/README.md)

[Further reading](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
