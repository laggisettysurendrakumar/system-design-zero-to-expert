# Online Banking System

[Previous case](13-ticket-booking-system.md) · [Case index](README.md) · [Next case](15-distributed-job-scheduler.md)

**Before you start.** Know how a database transaction groups writes and how to represent money as integer minor units.

**Learning objective.** Design a repeat-safe internal transfer and verify that posted entries balance.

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

## High-level design (HLD)

The transfer API authenticates the caller and checks account authority. A ledger service owns the posting transaction. It writes an immutable debit and credit under one transfer ID and records a durable outcome. A read projection can serve account history while the confirmation path checks the committed version. A reconciliation process compares journal totals with the corresponding account movements. The model covers internal transfers in one currency only.

```mermaid
flowchart TD
  A["Authorized transfer request"] --> B["Ledger service"]
  B --> C["Accounts and posted entries"]
  B --> D["Committed transfer outbox"]
  D --> E["Statement projection"]
  E --> F["Account activity view"]
```

## Low-level design (LLD) and data model

Transfer(id, customer, attemptKey, source, destination, amountMinor, currency, state) is unique per customer and attempt. Entry(transferId, leg, accountId, signedMinor) is unique per leg. Validate distinct accounts, positive amount and matching currency. Lock accounts in canonical order, verify available funds after existing reservations and insert equal opposite entries with the posted state in one transaction. A repeated key must match the immutable request fields. Correct a posting with a linked reversing transfer so the original evidence remains available.

## Cinema walkthrough

1. A cinema moves 2,500 minor units from its ticket account to its concessions account in a synthetic internal ledger. Starting balances are 10,000 and 2,000.
2. The ledger records minus 2,500 and plus 2,500 together. The new balances are 7,500 and 4,500. The client loses the confirmation.
3. A repeated request with the same attempt key returns the original transfer. Verify that the sum remains 12,000 and that only one pair of entries exists.

**Compare another domain.** A university transfers meal credits between two campus wallets. A balanced transfer still requires permission and sufficient available credit. Two simultaneous outgoing transfers can each look affordable until both try to spend the same balance.

## Cost model and scaling stages

At 100 transfers per second, a peak hour produces 360,000 transfers and at least 720,000 entry rows. At 250 bytes per entry this is about 180 MB before indexes, audit history and replication. Three copies occupy about 540 MB. At a hypothetical 0.20 units per thousand entry writes the two posting legs alone cost 144 units per peak hour.

1. **Start.** Start with one transactional ledger and an independent reconciliation report.
2. **Scale.** Scale historical reads separately. Measure contention on shared accounts before partitioning any posting path that must remain atomic.
3. **Recover.** After interruption, query the committed transfer by identity, compare entry pairs and balances, quarantine inconsistencies and rebuild projections from verified postings.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
balances = [10000,2000]
posted = set()
for key,amount in [("X",2500),("X",2500),("Y",8000)]:
    if key not in posted and 0<amount<=balances[0]:
        balances[0] -= amount
        balances[1] += amount
        posted.add(key)
print(balances,sum(balances),len(posted))
```

Expected output

```text
[7500, 4500] 12000 1
```

The duplicate X has no second effect. Y exceeds the remaining available balance. This sequential example does not model crash durability or concurrent isolation. In Lab 09 use two sessions to reason about simultaneous debits and where to recheck available funds.

## Tradeoffs and production signals

Maintain explicit accounting invariants and separation of duties. Do not treat generic encryption or a UI check as sufficient bank controls. Authorize reads per account and limit operational access. Use representative synthetic drills and independent reconciliation before making any reliability claims.

## Practice

The transfer endpoint returned a timeout. May the app immediately offer “try again” with a new transfer ID?

<details>
<summary>Worked answer</summary>

Not safely. It should look up or retry the original operation identity. A new ID can request a second valid transfer while the first has already posted.

</details>

## Interview scenario

If every transfer sums to zero, can the ledger still be wrong?

<details>
<summary>Worked answer</summary>

Yes. A duplicate balanced transfer preserves the total while charging the sender twice. Verify authorization, unique business identity, account ownership, currency, amount and expected entry cardinality as well as the signed sum.

</details>

## What to remember

A balanced journal is necessary. Also preserve uniqueness, authorization and concurrency rules, and make recovery depend on recorded evidence.

## Further reading and practice

[C# lab — postgres transaction isolation](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)

[Further reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
