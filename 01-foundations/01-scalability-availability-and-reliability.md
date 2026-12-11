# Scalability, availability and reliability

[Previous reading](../README.md) · [Module](README.md)

**Design question** · Can we open ticket sales without breaking our promise to buyers?

A scalable service can handle more work as resources grow while still meeting its targets. Availability measures whether users can get a usable result. Reliability asks whether the system continues performing correctly over time. A site can answer every request quickly while issuing duplicate tickets.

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
