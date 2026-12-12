# Error Budgets

[Previous lesson](08-slas.md) · [Module index](README.md) · [Next lesson](10-failure-modes.md)

**Before you start.** Understand the bad-event fraction allowed by an SLO.

**Learning objective.** Calculate remaining budget and decide when to slow a rollout.

## What it means

An **error budget** is the amount of unreliability an SLO allows in its measurement window. A **burn rate** is how quickly that budget is being spent relative to an even pace.

## Why it matters

A budget turns a reliability target into a decision about releases and remediation. Spending the budget is not a goal; uncontrolled spending can leave no room for more change.

## Everyday analogy

A theater allows a small number of missed timing targets over a month while improving service. If half of that allowance disappears one Saturday, the team investigates now instead of waiting for month-end.

## Follow a booking request

1. Compute the allowed bad fraction as one minus the objective fraction.
2. Track actual bad eligible attempts in the rolling window and compare short and long burn periods.
3. Apply an agreed release or incident policy when fast burn persists.
4. Diagnose by region and route, and use customer outcomes to decide when restoration is real.

## Worked example

For a 99.9% target the bad fraction is 0.1%. A sustained 1% bad rate is 10 times the nominal burn rate, under the same SLI definition. With one million eligible attempts in the window the budget is about 1,000; traffic patterns still determine how quickly that count is consumed.

## Decision walkthrough — Evaluate rollout

The cinema allows 1,000 bad checkouts among one million attempts. It has already recorded 650, leaving 350. A release causes 20 failures per minute while the baseline produces another five. At 25 per minute the remaining allowance lasts 14 minutes under fixed assumptions. Pause expansion, compare cohorts and disable the feature if evidence supports it. After recovery, verify that the bad-event rate falls. Changing a flag does not restore previously spent budget.

```mermaid
flowchart TD
  A["Evaluate rollout"] --> B{"Burn and impact acceptable?"}
  B -->|Yes| C["Continue limited rollout"]
  B -->|No| D["Pause and inspect cohorts"]
  D --> E{"Recovered within policy?"}
  E -->|Yes| C
  E -->|No| F["Disable affected path and investigate"]
```

**A second domain.** A campus portal tolerates 100 failed submissions per term. Thirty failures on a deadline morning matter even if the budget remains positive. Pair the long-window budget with fast alerts for urgent user impact.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
allowed,spent = 1000,650
for per_minute in [5,25,50]:
    print((allowed-spent)//per_minute,end=" ")
```

Expected output

```text
70 14 7
```

These projections assume no old failures leave the window and the total allowance is fixed. Real rolling windows change. Lab 22 offers a reversible feature switch. Decide which indicator would justify using it.

## Design tradeoffs and production signals

Use multiple windows to distinguish a sustained burn from a small low-volume spike. Avoid gaming exclusions or rolling averages. Make policy proportional: corrective changes may be welcome even if a team pauses risky launches. Track forecast and actual consumption.

## Practice

A release burns 20% of the monthly budget in an hour and then recovers. Should the team ignore it because the monthly SLO is still green?

<details>
<summary>Worked answer</summary>

No. It should investigate the event and apply the agreed policy. Fast burn shows the system could exhaust the budget quickly if the problem returns.

</details>

## Interview scenario

A service spends 10% of its budget in one hour. Does that always mean ten hours remain?

<details>
<summary>Worked answer</summary>

Only under a specific constant-rate assumption, and 90% remaining at that rate lasts nine more hours. Forecast traffic, rolling expiry and other incidents. Use several alert windows.

</details>

## What to remember

Use the remaining allowance and current burn to guide action. A budget is a planning tool, not permission to ignore urgent failures.

## Further reading and practice

[C# lab — feature flags](../hands-on-labs/csharp/22-feature-flags/README.md)

[Primary reading](https://sre.google/workbook/alerting-on-slos/)
