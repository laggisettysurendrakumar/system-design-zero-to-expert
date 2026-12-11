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
