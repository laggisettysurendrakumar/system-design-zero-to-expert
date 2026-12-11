# Scalability, availability and reliability

[Previous reading](../README.md) · [Module](README.md)

## What it means

**Scalability** is a system’s ability to handle a growing amount of work. To describe it precisely, name what is growing (users, requests or stored data), what resources you can add and what level of service must still hold. A system can be fast today and scale poorly as demand grows.

**Availability** describes how often people can use the service when they need it. First define a usable result. You can then count the share of requests that receive one, or the share of time the service is usable.

**Reliability** is the ability to keep performing a promised function correctly over a period of time under stated conditions. The promise includes what happens to work the system has already accepted. A response saying “saved” is only trustworthy if the data survives the failures the service promises to tolerate.

## Why it matters

Each quality answers a different design question. Growth raises “Can we serve more people?” Interruptions raise “Can people use it now?” Incorrect or lost results raise “Can people depend on what it did?” These qualities overlap. A crash can hurt both availability and reliability. Tracking them separately helps you decide whether to add capacity, restore access or fix how results are recorded.

## Apply the concept

**Can we open ticket sales without breaking our promise to buyers?**

Think of a cinema with several cashiers sharing a seat chart. Extra cashiers help until everyone queues for the chart. In software, two cashiers may also have conflicting copies of that chart.

### Follow the booking

1. A buyer asks for available seats. A slightly old display can be acceptable if the final reservation checks current ownership.
2. The reservation service attempts a conditional change from free to held. Only one writer should succeed. A competing buyer gets a clear sold-out result.
3. Payment confirmation turns the hold into a booking. If the response disappears, a second request carrying the same operation identifier must retrieve the original outcome.

Count correct, timely results over eligible attempts. A legitimate sold-out result can be good. A technical timeout disguised as sold-out is a failure. Separately audit the invariant, a rule that must always hold, of one confirmed owner per seat.

```mermaid
flowchart LR
    A["Buyer"] --> B["Reservation service"]
    B --> C["Seat ledger"]
```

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

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
