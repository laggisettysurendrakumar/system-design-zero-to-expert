# Ticket Booking System

[Previous case](12-e-commerce-platform.md) · [Case index](README.md) · [Next case](14-online-banking-system.md)

**Before you start.** Understand conditional updates, expiry and payment uncertainty.

**Learning objective.** Protect one seat across concurrent buyers, expiration and a late payment.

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

## High-level design (HLD)

The cinema serves seat maps from a read model. A hold request goes to the inventory owner for the show. The holder receives an expiry and an opaque hold reference. Payment processing takes place outside the inventory transaction. Confirmation checks the same hold identity and server time. A cleanup worker can reclaim expired capacity, but correctness cannot depend on that worker running precisely on time.

```mermaid
flowchart TD
  A["Seat selection"] --> B["Hold service"]
  B --> C["Authoritative show inventory"]
  B --> D["Durable hold and payment workflow"]
  D --> E["Guarded confirmation"]
  E --> F["Ticket and receipt event"]
```

## Low-level design (LLD) and data model

Slot(showId, seatId, state, holdId, expiresAt, version) uses a composite primary key. Hold(id, buyer, requestId, state) is unique per buyer and request. Booking(id, holdId, paymentRef) enforces one confirmed outcome per hold. Claim all requested slots in deterministic order under one transaction. If any slot is unavailable, roll back the group. Confirmation must match owner, hold ID, state, current version and an unexpired deadline. Persist the booking and receipt intent together.

## Cinema walkthrough

1. At second zero Mira holds A12 under H1 until second 300. A second buyer sees an old map but cannot acquire the occupied slot.
2. At second 300 the exclusive expiry boundary is reached. Dev acquires A12 under H2. The slot version advances even if a cleanup worker has not run.
3. At second 301 payment success for H1 arrives. Record the financial outcome, refuse to overwrite H2 and reconcile Mira’s reversal. Only H2 can now confirm A12.

**Compare another domain.** A clinic appointment uses the same exclusive-slot rule. A patient rescheduling may need to keep the old slot until a new one is reserved. Treat the move as a separate all-or-nothing policy.

## Cost model and scaling stages

At 50,000 map reads per second and a 98% hit rate, 1,000 reads per second reach the origin. At 90% that becomes 5,000. For a 20 kB map that is 20 versus 100 MB/s. A peak hour at the higher miss rate moves 360 GB from origin. At an illustrative 0.04 units per GB this is 14.4 units before viewer delivery and writes.

1. **Start.** Start with one transactional inventory owner and separate indexed map reads.
2. **Scale.** Partition by show when independent shows saturate the writer. For one hot show use bounded admission and protect adjacent-seat transactions before subdividing it.
3. **Recover.** After a stall, invalidate outdated maps, reconcile captured payments by hold ID and verify no show-seat pair has two active confirmations.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
slot = {"hold":"H1","until":300}
for t,claim in [(299,"H2"),(300,"H2")]:
    if t>=slot["until"]:
        slot = {"hold":claim,"until":t+300}
    print(slot["hold"],end=" ")
print(slot["hold"]=="H1" and 301<slot["until"])
```

Expected output

```text
H1 H2 False
```

A one-second change determines who owns the slot. A delayed H1 confirmation fails even though the current slot has time remaining. Lab 09 supplies two real sessions. Add the identity and expiry checks to the decision you would test under contention.

## Tradeoffs and production signals

A queue or rate limit protects capacity, but database invariants enforce ownership. Partition by show when it preserves common transactions; use other measures for a hot show. Track conflict rate, stale read age, expired holds, duplicate attempts and confirmed payments lacking a booking.

## Practice

Can the service simply trust the browser countdown when deciding that a hold is still valid?

<details>
<summary>Worked answer</summary>

No. Device clocks and network delays differ. Verify expiry and ownership inside the authoritative state transition using a consistent server-side rule.

</details>

## Interview scenario

Would a distributed cache lock alone prevent a double booking?

<details>
<summary>Worked answer</summary>

A paused holder can resume after lease expiry. The inventory store must reject stale ownership using a guarded write or enforced token. Keep payment reconciliation independent of cache state.

</details>

## What to remember

The map is a hint. Hold identity, authoritative time and a conditional commit determine the ticket.

## Further reading and practice

[C# lab — postgres transaction isolation](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)

[Further reading](https://www.postgresql.org/docs/current/explicit-locking.html)
