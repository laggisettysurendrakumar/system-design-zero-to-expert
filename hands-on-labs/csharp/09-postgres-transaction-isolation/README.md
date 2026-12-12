# Lab 09: See transaction isolation across two PostgreSQL sessions

A buyer reads “seat available,” another transaction commits a change, and the first buyer reads again. Which answer is valid depends on the transaction's **isolation level**. This C# console app opens two actual PostgreSQL connections and controls the order of operations explicitly. No sleep or concurrent scheduler luck is required.

Read the [isolation-level lesson](../../../04-databases-and-storage/18-transaction-isolation-levels.md). Run only the disposable Docker Compose stack with synthetic data.

## 1. Run

From the repository root, with Docker Compose v2 and Bash:

```sh
bash hands-on-labs/csharp/09-postgres-transaction-isolation/check-local.sh
```

The first trace shows `ReadCommitted` changing seat 1 from True to False and the count from 2 to 3. The next trace shows `RepeatableRead` preserving the original values. In the distinct-row write exercise, Repeatable Read allows both commits and leaves zero seats. The Serializable variant observes SQLSTATE `40001` and verifies one remaining seat.

## 2. Follow the timeline

1. [Program.cs](Program.cs) opens a setup connection and independent A/B connections. The fixture uses a generated disposable schema, cleaned up in a finally block. The Compose helper also removes its database volume.
2. A's transaction reads two free seats. B changes seat 1 and inserts two more available seats, then commits. A rereads the same row and count.
3. PostgreSQL Read Committed uses a fresh snapshot for later statements. Repeatable Read keeps A's original snapshot; it sees neither B's committed change nor the new rows during that transaction. Other engines can implement isolation levels differently.
4. For the Serializable case, both transactions first see two free seats and independently plan to sell a different seat while preserving one free seat. The runnable Repeatable Read version shows both commits breaking that invariant. PostgreSQL Serializable rejects that unsafe overlap, and the console verifies the final committed state.
5. A real client must retry the **whole** transaction when appropriate, after re-reading the rule, not retry only the final SQL statement using stale observations. Don't put irreversible external work inside a blind database retry.

## 3. Compare the guarantees

The first experiment illustrates a changing row and changing result set. The second is a write-skew example: writers touch different rows while relying on one cross-row promise. Optimistic/conditional or constraint-based designs can also guard particular invariants; choose and test the actual business rule.

**Practice:** Change the rule to “this single seat must never be allocated twice.” Explain why one atomic conditional update on that seat may be enough even without using Serializable for the entire checkout. Then explain what additional coordination is needed for “at least one of these two seats must stay free.”

[PostgreSQL transaction isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
