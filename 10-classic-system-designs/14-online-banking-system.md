# Online Banking System

[Previous case](13-ticket-booking-system.md) · [Case index](README.md) · [Next case](15-distributed-job-scheduler.md)

## What we are building

A banking app displays accounts and submits transfers, but the core problem is preserving trustworthy financial records. A **double-entry ledger** records balanced debit and credit entries for each posted transfer. This hypothetical design is educational, not financial or compliance advice.

## Scope and promises

Start with internal transfers in one currency; external rails and jurisdictional requirements need separate review. Assume 2,000 account reads/s and 100 transfer attempts/s at peak. Specify that user-visible completed transfers reconcile to authoritative entries.

## Size the first version

At 100 successful transfers/s, at least 200 posted lines/s are needed in simple double entry before audit, index, and event overhead. Hot shared accounts can contend even if aggregate capacity fits. Test balance and overdraft rules at that hotspot.

## API and stored state

`POST /transfers` binds a stable attempt key to source account, destination, currency and amount. `GET /transfers/{id}` exposes state. Store immutable ledger entries, a transfer identity, and a reserved/posted balance model under verified consistency rules.

## Follow the request

1. Authenticate and authorize account actions and validate amount and currency.
2. In a suitable authoritative transaction, enforce available funds and record equal debit and credit for a posted internal transfer.
3. Emit notification and reporting work after commit via a durable outbox. Replay must not send alerts or post money again by default.
4. For corrections, post compensating entries with authorization and audit rather than deleting posted history.

## Failure and recovery

A client times out after submission, then sends the same attempt ID. Resolve the existing transfer instead of creating a second debit. If replicas lag, the authenticated confirmation path reads an appropriate committed version. Track ledger imbalances, unresolved states, conflicting attempts, and recovery reconciliation.

## Tradeoffs and production signals

Maintain explicit accounting invariants and separation of duties. Do not treat generic encryption or a UI check as sufficient bank controls. Authorize reads per account and limit operational access. Use representative synthetic drills and independent reconciliation before making any reliability claims.

## Practice

The transfer endpoint returned a timeout. May the app immediately offer “try again” with a new transfer ID?

<details>
<summary>Worked answer</summary>

Not safely. It should look up or retry the original operation identity. A new ID can request a second valid transfer while the first has already posted.

</details>

[Further reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
