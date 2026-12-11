# Idempotency

[Previous lesson](14-choreography-vs-orchestration.md) · [Module index](README.md) · [Next lesson](16-retries.md)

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

## Design tradeoffs and production signals

Use request identities for side effects that might repeat. A conditional `PUT` of a complete setting can be naturally idempotent, while “increase balance by 10” is not. Define replay authorization, retention and mismatched body behavior. Track duplicate attempts, in-progress collisions and duplicate downstream effects.

## Practice

Can the system use only an in-memory cache to remember every successful payment attempt?

<details>
<summary>Worked answer</summary>

Not safely if cache loss can erase the record during the retry window. Use a durable business or provider record and atomically coordinate your result with the side effect when supported.

</details>

[Primary reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
