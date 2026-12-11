# ACID Properties

[Previous lesson](15-database-transactions.md) · [Module index](README.md) · [Next lesson](17-base-properties.md)

## What it means

**ACID** names four characteristics of database transactions. **Atomicity** means all changes in the transaction take effect or none do. **Consistency** means valid operations preserve defined data rules. **Isolation** controls how concurrent transactions interact. **Durability** describes which committed changes survive failures under the stated setup.

## Why it matters

The four words answer different questions. They help a team avoid treating “we use a transaction” as proof that it cannot sell the same seat twice, lose a recent write on failover, or show an inconsistent result.

## Everyday analogy

Think of updating a shared ledger and issuing a ticket. Both entries land together, the ledger follows its rules, another clerk cannot observe forbidden intermediate states, and accepted entries still exist after a restart. Real databases expose different isolation levels and durability settings; those details are not visible in the analogy.

## Follow a booking request

1. Claim the seat and insert the hold together (**atomicity**).
2. Enforce valid references and one active claim per seat. Code must implement rules the schema does not express (**consistency**).
3. Run two simultaneous claims and check what each can see or update at the selected isolation level (**isolation**).
4. Test restart and failover against configured logging and acknowledgement rules (**durability**). A local durable commit and survival of a regional loss are different claims.

## Worked example

Two checkout transactions both decide a seat is free from an earlier query. If neither uses an appropriate constraint, conditional change, or isolation strategy, the data model may permit conflicting actions. Atomicity still works when each individual transaction either fully commits or fully rolls back. The problem is that other requirements were not enforced.

## Design tradeoffs and production signals

Write down the invariant and the failure assumptions before selecting settings. ACID consistency is about data rules, not the same “consistency” label used in the CAP theorem. Check the engine's exact isolation and durability behavior; monitor constraint failures, retries, log flush delays, replica acknowledgements, and restore outcomes.

## Practice

The app committed correctly on the leader, then an asynchronously replicated follower was promoted and the last row disappeared. Which promise should you investigate?

<details>
<summary>Worked answer</summary>

Investigate the configured durability and failover contract. Local commit durability and remote survival are different. Find out where the write was durable and which acknowledged changes the new leader was allowed to miss.

</details>

[Primary reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
