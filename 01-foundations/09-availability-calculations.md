# Availability calculations

[Previous reading](../01-foundations/08-capacity-planning.md) · [Module](README.md)

## What it means

An **availability calculation** measures the fraction of a defined observation window in which a service met its usability promise. For a request-based measure, divide good eligible requests by all eligible requests. For a time-based measure, divide usable time by total observed time. Multiply the fraction by 100 to express it as a percentage. Define “good,” the window and the measurement point before doing the arithmetic.

## Why it matters

A percentage lets a team turn “usually works” into a promise it can check. The fraction outside the target is the **error budget**, the amount of failure allowed over that window. The choice of measure matters because one minute at peak traffic can affect more people than an hour overnight.

## Apply the concept

**How much failure can a launch absorb?**

A store that closes during its busiest minute loses more customers than one that closes at dawn. Request weighting captures part of that difference.

### Compute two budgets

A 30-day month contains 43,200 minutes. A time target of 99.95% allows 21.6 bad minutes. With ten million eligible requests, a separate request target of 99.95% allows 5,000 bad requests. An outage affecting 200 requests a second spends that entire request budget in 25 seconds.

For two independent mandatory components each available 99.9% of the time, simultaneous availability is 0.999 × 0.999 = 99.8001%. For two interchangeable independent replicas where either can serve all traffic and failover is perfect, both fail with probability 0.001 squared. The resulting 99.9999% estimate collapses if they depend on a shared failing database.

Measure at the user boundary. A failed gateway may prevent requests from reaching server logs. Add external probes and compare them with client observations.

```mermaid
flowchart LR
    A["User attempt"] --> B["Gateway"]
    B --> C["Required database"]
```

## Count a partial outage

A search app serves two cities. In a ten-minute window City A sends 9,000 eligible searches and all succeed. City B sends 1,000 and 200 fail. Fleet request availability is 9,800 / 10,000 = 98%. The local experience in City B is 800 / 1,000 = 80%. A simple average of the two city percentages gives 90%, which answers a different question by assigning equal weight to cities.

A 99.9% request objective for these 10,000 searches allows ten failures. Observing 200 failures consumes twenty times that window’s allowance. For a monthly objective, calculate the monthly budget separately. Ten bad minutes alone do not determine how many monthly requests failed.

**Make a prediction.** Which two charts should the incident lead see?

<details>
<summary>Compare your reasoning</summary>

Show the overall count of good and eligible requests plus the same ratio split by city. Keep denominators visible so a tiny sample does not look as decisive as thousands of failures.

</details>

## Check your reasoning

A release causes 800 bad requests out of the monthly allowance above. What fraction remains?

<details>
<summary>Worked solution</summary>

4,200 remain, or 84%, assuming no other failures and the same final request volume. Reassess the denominator as volume changes.

</details>

## Interview follow-up

Can two replicas meet five nines if their only gateway is available 99.9% of the time?

<details>
<summary>Compare your answer</summary>

The gateway is mandatory, so end-to-end time availability cannot exceed its availability in this design.

</details>

[Further reading · Service level objectives](https://sre.google/sre-book/service-level-objectives/)
