# Scalability, availability and reliability

[Previous reading](../README.md) · [Module](README.md)

**Start here.** You need only basic percentages. A *request* is one attempt to ask a service to do something. A *worker* is a running program that handles requests. A *database* stores records that workers can read and change.

By the end, you should be able to explain why a faster service can still lose bookings, calculate how often buyers get a usable answer and choose a test that would expose a double booking.

## What it means

**Scalability** is a system’s ability to handle a growing amount of work. To describe it precisely, name what is growing (users, requests or stored data), what resources you can add and what level of service must still hold. A system can be fast today and scale poorly as demand grows.

**Availability** describes how often people can use the service when they need it. First define a usable result. You can then count the share of requests that receive one, or the share of time the service is usable.

**Reliability** is the ability to keep performing a promised function correctly over a period of time under stated conditions. The promise includes what happens to work the system has already accepted. A response saying “saved” is only trustworthy if the data survives the failures the service promises to tolerate.

## Why it matters

Each quality answers a different design question. Growth raises “Can we serve more people?” Interruptions raise “Can people use it now?” Incorrect or lost results raise “Can people depend on what it did?” These qualities overlap. A crash can hurt both availability and reliability. Tracking them separately helps you decide whether to add capacity, restore access or fix how results are recorded.

### How to tell the three qualities apart

| Question | What to hold fixed | Evidence to collect |
| --- | --- | --- |
| Can we serve more buyers? | The mix of operations and the response deadline | Completed work per second and the number of requests still waiting as demand rises |
| Can buyers use the service? | The definition of a good result and the observation period | Good responses divided by all eligible attempts, including timeouts |
| Can buyers depend on a confirmation? | The exact promise and failure conditions | Confirmation records compared with the tickets people can retrieve after a failure |

Availability and reliability overlap. A service can recover quickly from frequent interruptions, giving it high time availability while repeatedly cutting short long-running jobs. To measure the reliability of those jobs, follow each one from start to completion. Decide first whether a successful restart counts or whether the job must finish without interruption.

## Apply the concept

**Can we open ticket sales without breaking our promise to buyers?**

Think of a cinema with several cashiers sharing a seat chart. Extra cashiers help until everyone queues for the chart. In software, two cashiers may also have conflicting copies of that chart.

The paper chart also hides an important detail. Two programs can both read “free” before either has written “held.” A **hold** is a temporary claim that gives a buyer time to pay. A **confirmation** is the final promise that the buyer owns the seat for that show. We need separate rules for each stage.

### Follow the booking

1. A buyer asks for available seats. A slightly old display can be acceptable if the final reservation checks current ownership.
2. The reservation service attempts a conditional change from free to held. Only one writer should succeed. A competing buyer gets a clear sold-out result.
3. Payment confirmation turns the hold into a booking. If the response disappears, a second request carrying the same operation identifier must retrieve the original outcome.

Count correct, timely results over eligible attempts. A legitimate sold-out result can be good. A technical timeout disguised as sold-out is a failure. Separately audit the invariant, a rule that must always hold, of one confirmed owner per seat.

### Two buyers, one seat and a lost reply

Both buyers saw A1 on the map. Mira sends request K, where K is a value her app generates once for this attempt. Ravi sends a separate request R. The service must decide which claim wins even when the requests arrive together.

```mermaid
sequenceDiagram
    participant M as Mira
    participant S as Booking service
    participant D as Shared database
    participant R as Ravi
    M->>S: Hold A1 with key K
    R->>S: Hold A1 with key R
    S->>D: Claim free A1 and record K together
    D-->>S: Saved hold H7
    S--xM: Reply lost
    S->>D: Claim free A1 for R
    D-->>S: Already held
    S-->>R: Offer another seat
    M->>S: Retry K for A1
    S->>D: Find original result for Mira and K
    D-->>S: H7 with original expiry
    S-->>M: Return H7
```

In this particular ordering, Mira wins. An **atomic** claim means the availability check and change succeed as one indivisible operation. A second writer cannot slip between the check and the change. Storing the successful result in the same transaction lets another worker recover it after a crash.

The lost response is an availability failure for Mira’s first attempt. The saved hold still exists. Ravi’s rejection is a correct answer. Retrying the same operation without creating another hold is called **idempotency**. Look up the original result before treating the retry as a new claim. Bind the key to the buyer and the request details, and reject reuse with a different seat. Replaying an expired hold must preserve its expiry.

### Work through the launch numbers

Assume a one-minute trial. Every valid attempt must receive a correct answer within 500 milliseconds. Count a timely, truthful “already held” as good. Count a missing response as bad even if the database wrote the record. These numbers are teaching examples.

| What the buyer observed | Attempts | Good attempts |
| --- | ---: | ---: |
| Hold issued within the deadline | 7,200 | 7,200 |
| Seat genuinely occupied, answered in time | 2,700 | 2,700 |
| Correct answer after the deadline | 60 | 0 |
| No response | 40 | 0 |
| **Total** | **10,000** | **9,900** |

1. **Availability** is 9,900 ÷ 10,000 = **99%**. Counting only successful holds would give 72%, which describes the share of attempts that got a hold.
2. **Good throughput** is 9,900 ÷ 60 = **165 usable answers per second**. This is an average. Check whether the queue grew during the busiest seconds.
3. **Scalability** requires another trial. Repeat with the same seat popularity, operation mix and deadline. Increase demand, record the waiting queue and change one resource at a time.
4. **Reliability** needs evidence beyond this minute. After a restart, can buyers still retrieve every confirmed ticket? Did two people ever receive confirmation for the same seat and show? Compare the confirmations sent with the stored records. A later correction to a database row can conceal an earlier broken promise.

If the goal was 99.9%, only ten bad attempts were allowed. The system produced 100. Even eliminating all 40 missing responses would leave 60 late results, so a fix aimed only at lost replies would miss the goal.

### Choose the next change

| Evidence | First change to investigate | Cost or limitation |
| --- | --- | --- |
| Workers are busy, requests queue up and storage has spare capacity | Add a worker and repeat the load test | More workers open more database connections |
| Most requests wait for one popular seat | Keep the claim transaction short and move optional work outside it | Competing claims still need a single winner |
| The seat map works but the ownership database is unreachable | Allow browsing with a visible freshness warning and pause new confirmations | Some buyers must wait, and the map may be stale |
| Buyers receive duplicate confirmations after a retry | Save a unique claim and the original operation result together | Retaining results costs storage and requires a documented retry window |

## Try it yourself · Can two workers both win?

**Predict first.** Two workers each read “free.” One updates the seat before the other writes. What happens if the second worker trusts its earlier read?

Save the following as `seat.py` and run `python3 seat.py` with Python 3 and its built-in SQLite module. The database lives in memory and disappears when the process exits. The program deliberately chooses the order of events so you can reproduce the race by hand.

```python
import sqlite3


def run_trial(conditional):
    db = sqlite3.connect(":memory:")
    try:
        db.execute("CREATE TABLE seats (seat TEXT PRIMARY KEY, owner TEXT)")
        db.execute("INSERT INTO seats VALUES ('A1', NULL)")
        buyers = ["Mira", "Ravi"]
        # Both readers finish before either writer acts.
        for buyer in buyers:
            owner = db.execute("SELECT owner FROM seats WHERE seat = 'A1'").fetchone()[0]
            assert owner is None

        sql = "UPDATE seats SET owner = ? WHERE seat = 'A1'"
        if conditional:
            sql += " AND owner IS NULL"

        accepted = []
        for buyer in buyers:
            with db:
                changed = db.execute(sql, (buyer,)).rowcount
            if changed == 1:
                accepted.append(buyer)
        final_owner = db.execute("SELECT owner FROM seats WHERE seat = 'A1'").fetchone()[0]
        return accepted, final_owner
    finally:
        db.close()


unsafe = run_trial(False)
guarded = run_trial(True)
print("Earlier read only:", unsafe)
print("Conditional write:", guarded)
assert unsafe == (["Mira", "Ravi"], "Ravi")
assert guarded == (["Mira"], "Mira")
```

<details>
<summary>Expected output and explanation</summary>

```text
Earlier read only: (['Mira', 'Ravi'], 'Ravi')
Conditional write: (['Mira'], 'Mira')
```

In the first trial both updates change a row, so both buyers are told they won. Ravi’s write replaces Mira’s name. In the second trial the database checks the current owner while writing. Ravi’s update changes zero rows. The earlier display can be stale without breaking the claim rule.

Swap the order of the buyers and update your expected results. The guarded version must still accept exactly one buyer, and that name must match the final owner. A test that only counts rows in the table would pass both versions.

</details>

This simulation uses one connection and an explicit sequence of events. It teaches the write condition. Real concurrent requests, expiration, durable retry records and payment recovery require additional tests.

### Take the next step in C#

The [ASP.NET Core lab](../hands-on-labs/csharp/01-rest-api/README.md) starts a local server and races eight buyers for one seat. With the .NET 10 SDK installed, run the store checks from the repository root first.

```sh
dotnet run --project hands-on-labs/csharp/01-rest-api/tests/HoldStoreChecks.csproj -c Release
```

Read [HoldStore.Create](../hands-on-labs/csharp/01-rest-api/HoldStore.cs). Find the lock that admits one writer at a time, the dictionary that remembers attempt keys and the check for an active hold. Explain what changes when a second independent server starts. Each process owns its own lock and records. To preserve one winner across processes, coordinate the write through a shared authority. To recover after restart, that authority needs durable storage.

## Three questions about a school results portal

Imagine releasing exam results at noon. Start with three separate observations. **How many students can it serve?** Compare 100 and 1,000 simultaneous visitors under the same response-time target. **Can a student get a result now?** Count successful lookups among eligible attempts. **Can the student trust what comes back?** Compare each returned mark with the approved record. Answering the wrong student’s query with a fast 200 response fails the service promise.

| Trial | Observation | What you can conclude |
| --- | --- | --- |
| 100 visitors | 99 receive the correct result within one second | The observed success fraction is 99/100 for this trial. |
| 1,000 visitors | 700 do so and the queue keeps growing | This configuration fails the target at the higher load. |
| Two workers, 1,000 visitors | 990 receive the approved result in time, but five marks change after refresh | Capacity improved. Investigate consistency before declaring the release reliable. |

**Make a prediction.** Would you report the 99% timely-result figure from the last row as the only launch metric?

<details>
<summary>Compare your reasoning</summary>

Report the latency-and-success fraction alongside a correctness check across repeated reads. Define the expected mark version first. A legitimate correction and an inconsistent replica can look identical to a student.

</details>

## Check your reasoning

At 500 attempts per second, 490 complete correctly in time. Doubling servers yields 980 good results out of 1,000. Did availability improve?

<details>
<summary>Worked solution</summary>

Both ratios are 98%. Good throughput doubled. Check duplicate confirmations independently because a timing dashboard cannot detect them.

</details>

## Interview follow-up

Would two healthy servers guarantee reliable bookings?

<details>
<summary>Compare your answer</summary>

Both can share a flawed write path. Test concurrent claims and inspect the committed ownership records after lost responses.

</details>

## Interview and self-assessment

**Beginner.** Which result counts as good under the launch contract? A. A genuine seat conflict in 80 ms. B. A successful hold returned in 700 ms. C. A saved hold with a lost reply.

**Intermediate.** The service completes 180 requests per second while 200 arrive every second. The queue starts empty. How many requests are waiting or still in progress after 30 seconds if none are dropped?

**Advanced.** One worker handles 100 requests per second. Four workers together handle 280 under the same deadline. What does the gap from ideal scaling tell you?

**Design review.** How would you prove that restoring the database after a crash preserved every ticket a buyer was promised?

<details>
<summary>Answers and evaluation criteria</summary>

1. **A.** The conflict is correct and timely. B misses the deadline. C leaves the buyer uncertain.
2. **600.** The unfinished workload grows by 20 each second. A bounded queue would eventually reject work, so measure rejected requests as well.
3. **2.8 times the original rate, or 70% of the ideal fourfold rate.** This observation alone cannot locate the constraint. Compare time waiting on the database, worker utilization and how evenly traffic was distributed. Repeat with two and three workers.
4. Keep an independent record of acknowledged confirmation IDs in a test client. Interrupt a test deployment during writes, restore it and compare each acknowledged ID, owner, show and seat with recovered state. Also check that two IDs never promised the same seat for the same show. Investigate uncertain requests separately using their operation keys.

</details>

## What to remember

Measure growth by repeating a workload, availability by counting usable results and reliability by testing the promise across time and failure. Before proposing another server, explain which measurement you expect it to improve and what would prove you wrong.

[Next lesson · Vertical and horizontal scaling](02-vertical-and-horizontal-scaling.md) · [Practice · Cinema launch review](assessment.md)

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
