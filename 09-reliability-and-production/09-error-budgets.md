# Error Budgets

[Previous lesson](08-slas.md) · [Module index](README.md) · [Next lesson](10-failure-modes.md)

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

## Design tradeoffs and production signals

Use multiple windows to distinguish a sustained burn from a small low-volume spike. Avoid gaming exclusions or rolling averages. Make policy proportional: corrective changes may be welcome even if a team pauses risky launches. Track forecast and actual consumption.

## Practice

A release burns 20% of the monthly budget in an hour and then recovers. Should the team ignore it because the monthly SLO is still green?

<details>
<summary>Worked answer</summary>

No. It should investigate the event and apply the agreed policy. Fast burn shows the system could exhaust the budget quickly if the problem returns.

</details>

[Primary reading](https://sre.google/workbook/alerting-on-slos/)
