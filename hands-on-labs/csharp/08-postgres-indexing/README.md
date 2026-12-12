# Lab 08: Compare PostgreSQL query plans from a C# console app

A booking history page lists one customer's 20 newest reservations. It should not normally inspect almost every record in the table to find them. This practice app executes an identical query before and after a composite index, then checks the results and parses the actual PostgreSQL execution plans.

Read the [indexing lesson](../../../04-databases-and-storage/08-indexing.md). Use Docker Compose v2 and Bash. The containers supply .NET 10, Npgsql, and PostgreSQL 17. This lab uses synthetic rows, private container networking and disposable database credentials. Do not point it at a production database.

## 1. Run and observe

```sh
bash hands-on-labs/csharp/08-postgres-indexing/check-local.sh
```

Expect a baseline plan that includes `Seq Scan` and a second plan using `lab_bookings_customer_recent_idx`. Both must return the same 20 rows in the same order. Plan-root local buffer hits/reads and execution times are printed for observation, not used as a performance threshold. The Compose project is torn down on exit. The database is never published on a host port.

## 2. Explain the fixture and query

1. [Program.cs](Program.cs) opens one Npgsql connection and creates a session-scoped temporary table. PostgreSQL's `generate_series` seeds 200,000 synthetic bookings spread evenly across 1,000 customers.
2. The query filters one customer, sorts by booking timestamp and ID descending, then limits to 20. The ID is the tie-breaker if timestamps are equal. The customer is a bound parameter; the same SQL and value are used for both runs.
3. PostgreSQL initially has no applicable index. The planner can scan and filter rows, then sort and take the newest.
4. The proposed index puts `customer_id` first so one customer's entries are contiguous. The next keys match the order, so the engine can often stop as soon as it finds 20 qualifying entries.
5. The console reads structured plan fields and separately compares the actual row sets. The presence of an index is not proof that it is used, and using an index is not proof that an incorrectly ordered query returns the right rows.

## 3. Interpret measurements carefully

`EXPLAIN ANALYZE` actually executes the SQL. The exercise uses a bounded read on a disposable temporary table. Do not paste it in front of arbitrary production statements. Cache warmth, dataset shape and PostgreSQL configuration affect timing and plan choice. Here the test asserts plans for a specific seed/environment, not universal behavior for all tables. An index uses additional disk and must be maintained on writes.

**Practice:** Set the query limit to all rows for a much less selective predicate, or build an index with the wrong leading column. What changes in the planner's work? Compare plan nodes and rows examined. Keep the original test expectations intact by making the experiment on a copy.

[Reading PostgreSQL EXPLAIN plans](https://www.postgresql.org/docs/17/using-explain.html)
