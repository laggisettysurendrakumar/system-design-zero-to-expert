# Idempotency

[Previous lesson](14-choreography-vs-orchestration.md) · [Module index](README.md) · [Next lesson](16-retries.md)

**Before you start.** Know why a timeout can hide a successful commit.

**Learning objective.** Define an idempotency key and distinguish a retry from conflicting reuse.

## What it means

An operation is **idempotent** when repeating the same intended operation produces no additional intended effect after the first success. An **idempotency key** is an application-provided identifier that lets the receiver recognize those repeats. Repeated requests need not have identical response bytes.

## Why it matters

Networks lose replies and queues can redeliver. A customer's retry should not make another charge or create a second booking when the first action already succeeded.

## Everyday analogy

A box office hands you a claim slip for one purchase attempt. Presenting it again gets the same booking status, not a new ticket. A new genuine purchase needs a new slip.

## Follow a booking request

1. The client creates a stable key for one booking attempt and presents it on every retry.
2. The booking service scopes it to an authenticated caller and operation. It checks a sanitized representation of the request so the same key cannot silently refer to a different seat.
3. Store the claim on the key and durable outcome alongside the business effect where possible. Handle concurrent repeats with a pending result or an outcome lookup.
4. Keep the key long enough for expected retries; record what happens beyond retention. Pass the same logical identity to downstream actions that must also deduplicate.

## Worked example

A customer repeats request X after the reply is lost. An idempotent path returns the original reservation, or a truthful pending status while it is being determined. Request Y for another seat is not a duplicate merely because it arrived soon afterward.

## Decision walkthrough — Receive purchase

A cinema accepts attempt X for A12. The first request reserves a record under tenant, buyer, operation and X. A simultaneous duplicate sees pending. Once complete, the same parameters retrieve the saved booking. Reusing X for A13 should fail rather than returning a misleading ticket. Retaining 100 new keys per second for one day creates 8.64 million records. At 250 bytes each that is 2.16 GB before indexes. Align retention with real retry and replay windows.

```mermaid
flowchart TD
  A["Receive purchase"] --> B{"Matching completed request?"}
  B -->|Yes| C["Return stored outcome"]
  B -->|No| D["Inspect pending operation"]
  D --> E{"Same request now complete?"}
  E -->|Yes| C
  E -->|No| F["Reject mismatch or report pending"]
```

**A second domain.** A warehouse prints shipping labels. Repeating a purchase request should retrieve the original label. A deliberate reprint is a separate operation with its own audit record.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
saved = {}
for key,seat in [("X","A12"),("X","A12"),("X","A13"),("Y","A13")]:
    action = "new" if key not in saved else "replay" if saved[key]==seat else "conflict"
    saved.setdefault(key,seat)
    print(action,end=" ")
```

Expected output

```text
new replay conflict new
```

The model classifies sequential requests. Real concurrent callers need atomic key reservation. In Lab 13 find where the processed marker and business effect become durable together.

## Design tradeoffs and production signals

Use request identities for side effects that might repeat. A conditional `PUT` of a complete setting can be naturally idempotent, while “increase balance by 10” is not. Define replay authorization, retention and mismatched body behavior. Track duplicate attempts, in-progress collisions and duplicate downstream effects.

## Practice

Can the system use only an in-memory cache to remember every successful payment attempt?

<details>
<summary>Worked answer</summary>

Not safely if cache loss can erase the record during the retry window. Use a durable business or provider record and atomically coordinate your result with the side effect when supported.

</details>

## Interview scenario

Two buyers submit different keys for A12. Does idempotency protect inventory?

<details>
<summary>Worked answer</summary>

The two intentions are distinct. Enforce a unique active claim or a guarded update on the show and seat separately. Each buyer must receive their own stable outcome.

</details>

## What to remember

Identify the intended operation and retain its outcome. Protect shared resources with independent business rules.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
