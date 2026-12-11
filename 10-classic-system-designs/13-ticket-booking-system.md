# Ticket Booking System

[Previous case](12-e-commerce-platform.md) · [Case index](README.md) · [Next case](14-online-banking-system.md)

## What we are building

A ticketing system assigns named seats to buyers during a sale. Many people may see the same seat as available, but only one valid hold or sale may own it for a given show.

## Scope and promises

Support browsing, time-bounded holds, payment and confirmation. Assume 50,000 peak seat-map reads/s and 500 hold attempts/s for a major event, with a five-minute hold. Measure confirmed booking correctness independently of browse speed.

## Size the first version

If 500 attempts/s all became successful holds and lasted five minutes, that would be 150,000 simultaneous holds in the simple upper bound; real inventory is lower and conflicts constrain successes. Protect the write path rather than queueing every attempt indefinitely. Cache the read side with a stated freshness rule.

## API and stored state

`GET /shows/{id}/seats`, `POST /holds` with attempt ID, `POST /holds/{id}/confirm`, and outcome lookup. Store one authoritative slot per show and seat, a state/version and hold expiry, plus payment and booking records.

## Follow the request

1. Serve approximate availability from a public read model.
2. At hold time, atomically claim the seat if available or expired under the authoritative clock. Use ordered locking or suitable transaction rules for adjacent multi-seat holds.
3. Revalidate the hold on confirmation; coordinate external payment through durable pending states rather than holding row locks.
4. Record booking and an outbox event together, and use outcome lookup when replies are lost.

## Failure and recovery

Buyer A's payment succeeds after their hold expires and buyer B gets the seat. Do not displace B or claim A was booked. Reconcile the payment, void or refund where appropriate, and give A an accurate status. Exercise the race by using a controllable test clock and two synthetic buyers.

## Tradeoffs and production signals

A queue or rate limit protects capacity, but database invariants enforce ownership. Partition by show when it preserves common transactions; use other measures for a hot show. Track conflict rate, stale read age, expired holds, duplicate attempts and confirmed payments lacking a booking.

## Practice

Can the service simply trust the browser countdown when deciding that a hold is still valid?

<details>
<summary>Worked answer</summary>

No. Device clocks and network delays differ. Verify expiry and ownership inside the authoritative state transition using a consistent server-side rule.

</details>

[Further reading](https://www.postgresql.org/docs/current/explicit-locking.html)
