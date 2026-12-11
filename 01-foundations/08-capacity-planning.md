# Capacity planning

[Previous reading](../01-foundations/07-functional-and-non-functional-requirements.md) · [Module](README.md)

## What it means

**Capacity** is how much work a resource can handle while meeting a stated target. **Capacity planning** connects expected demand to the resources that must be ready to serve it. It uses a forecast of the busy period, a measurement of what each resource can sustain and a decision about how much spare capacity to keep.

## Why it matters

If work arrives faster than the system can complete it, requests accumulate and people wait. Acquiring or warming extra resources may take longer than the surge itself. Planning helps decide how much to prepare in advance, what happens if a machine fails and when paying for additional capacity will actually improve service.

## Apply the concept

**How many workers should be warm before sales begin?**

A bus schedule needs spare seats and a plan for a broken bus. Applications also have downstream limits that every worker shares.

### Size from a test

Assume a representative load test found a worker can sustain 120 requests per second within the latency objective. Choose a planning factor of 70% to tolerate uneven routing and variability. Effective planned capacity is 84 requests per second. At 1,620 peak requests per second, round 1,620 / 84 up to 20. Add one worker for one failure.

For three equally sized zones with one entire zone unavailable, two surviving zones must provide 20 workers. Place ten per zone for 30 total. Check whether the database, network and connection budgets survive the same fault. For example, 30 pools of 20 allow 600 connections against a hypothetical limit of 400. Reduce pool size, reserve administrative capacity and measure queue wait.

If warming takes two minutes and the peak arrives in 20 seconds, reactive scaling arrives late. Prewarm predictable launches. For unexpected bursts, bound queues and shed optional work.

```mermaid
flowchart LR
    A["Forecast"] --> B["Measured capacity"]
    B --> C["Failure reserve"]
```

## Plan for a morning queue at a clinic

Suppose a clinic expects 72 check-ins during the busiest hour. At a measured three minutes per check-in, one desk can serve 20 per hour if continuously busy. Four desks offer 80 per hour, or 90% utilization at the forecast rate. That arithmetic says little about waiting when 20 people arrive on the same bus.

Now require the clinic to handle 72 per hour at a planned maximum of 75% utilization even after one desk closes. Each surviving desk contributes 20 × 0.75 = 15 planned check-ins per hour. Round 72 / 15 = 4.8 up to five surviving desks. Schedule six total. For servers, substitute measurements from a representative workload for the desk service time.

**Make a prediction.** Six desks are ready, but one shared printer handles only 60 required labels per hour. Where does the plan fail?

<details>
<summary>Compare your reasoning</summary>

At steady demand the printer backlog grows by 12 labels each hour. Extra desks cannot fix that constraint. Measure the dependency and decide whether printing can happen later or needs more capacity.

</details>

## Check your reasoning

A new endpoint lowers measured worker throughput to 90 requests per second. Keep the same factor and size three zones for one lost zone.

<details>
<summary>Worked solution</summary>

Each worker contributes 63 planned requests per second. Ceiling of 1,620 / 63 gives 26. Place 13 per zone, 39 total. Recheck the connection limit.

</details>

## Interview follow-up

When is a higher utilization target justified?

<details>
<summary>Compare your answer</summary>

Use measured variability, queue delay and recovery time. Smooth batch work with a generous deadline can tolerate higher utilization than a bursty interactive checkout.

</details>

[Further reading · Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
