# Availability calculations

[Previous reading](../01-foundations/08-capacity-planning.md) · [Module](README.md)

**Design question** · How much failure can a launch absorb?

Availability can be measured by good requests divided by eligible requests, or by usable time divided by observed time. A store that closes during its busiest minute loses more customers than one that closes at dawn. Request weighting captures part of that difference.

### Compute two budgets

A 30-day month contains 43,200 minutes. A time target of 99.95% allows 21.6 bad minutes. With ten million eligible requests, a separate request target of 99.95% allows 5,000 bad requests. An outage affecting 200 requests a second spends that entire request budget in 25 seconds.

For two independent mandatory components each available 99.9% of the time, simultaneous availability is 0.999 × 0.999 = 99.8001%. For two interchangeable independent replicas where either can serve all traffic and failover is perfect, both fail with probability 0.001 squared. The resulting 99.9999% estimate collapses if they depend on a shared failing database.

Measure at the user boundary. A failed gateway may prevent requests from reaching server logs. Add external probes and compare them with client observations.

```mermaid
flowchart LR
    A["User attempt"] --> B["Gateway"]
    B --> C["Required database"]
```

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
