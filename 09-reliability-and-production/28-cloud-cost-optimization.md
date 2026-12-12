# Cloud Cost Optimization

[Previous lesson](27-infrastructure-as-code.md) · [Module index](README.md) · [Next module](../10-classic-system-designs/README.md)

**Before you start.** Calculate a unit cost from total cost and completed work.

**Learning objective.** Compare savings using successful bookings and reliability constraints.

## What it means

**Cloud cost optimization** means delivering the needed customer outcomes and reliability without paying for avoidable resources. **Unit cost** is spend per meaningful unit, such as cost per successful booking rather than cost per machine.

## Why it matters

A cheaper server can be a poor deal if it doubles retry traffic or weakens recovery. Looking at work completed, demand, and product constraints helps make tradeoffs concrete.

## Everyday analogy

A theater measures cost per audience served. Running fewer checkout windows lowers staffing on paper, but if queues drive people away, the cost per successful sale could rise.

## Follow a booking request

1. Attribute spend to booking, browsing and reporting using supported tags and billing data.
2. Measure success rates, traffic mix, utilization, logs and inter-region data transfer. Establish reliability and latency guardrails first.
3. Try a measured change: schedule idle batch capacity appropriately, tune retention, or right-size a pool after load testing.
4. Compare cost per successful operation and customer outcomes before and after. Change one major variable at a time where practical.

## Worked example

In a synthetic month, spend is ₹100,000 and 200,000 bookings succeed, or ₹0.50 each. A change reduces spend to ₹90,000 but only 150,000 bookings succeed, or ₹0.60 each. The invoice fell while unit cost and customer outcomes got worse.

## Decision walkthrough — Evaluate savings

The cinema spends 1,200 illustrative cost units daily and confirms 60,000 bookings, or 0.020 units each. A smaller deployment costs 1,020 units but confirms only 45,000, or about 0.0227 each. The bill fell 15% while cost per success rose about 13.3%. Check demand and traffic mix before attributing the loss to downsizing. Restore capacity if slow checkout or failures breach the service objective. Track storage, network transfer and idle standby separately.

```mermaid
flowchart TD
  A["Evaluate savings"] --> B{"Lower unit cost within reliability target?"}
  B -->|Yes| C["Adopt measured change"]
  B -->|No| D["Adjust capacity or workload"]
  D --> E{"Retest meets both criteria?"}
  E -->|Yes| C
  E -->|No| F["Restore baseline"]
```

**A second domain.** A video school evaluates two encoders. Compare cost per successfully delivered viewing hour at the same quality and buffering target. A cheaper encoding job can increase transfer costs if it creates larger files.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for cost,success in [(1200,60000),(1020,45000)]:
    print(round(cost/success,4),end=" ")
```

Expected output

```text
0.02 0.0227
```

The units are hypothetical and exclude taxes or provider discounts. Lab 23 can supply a repeatable load profile. Compare successful outcomes under the same input rather than dividing cost by raw attempts.

## Design tradeoffs and production signals

Keep backup, failover and secure operations requirements visible. Account for risk from commitments, data transfer and projected growth. Monitor cost per unit plus service-level measures, budget alerts and tag coverage. Verify current rates before making any purchase decision.

## Practice

Autoscaling shows some capacity idle overnight. Is removing every idle instance necessarily a win?

<details>
<summary>Worked answer</summary>

No. It may reserve recovery capacity or absorb rapid bursts. Compare demand patterns, startup time, failure headroom and measured service impact before reducing it.

</details>

## Interview scenario

Should the team remove an idle standby to save money?

<details>
<summary>Worked answer</summary>

Compare the change with required recovery time and data loss limits. Test a cheaper recovery option first and include restoration time, transfer and operational effort. Idle capacity may be buying a required recovery guarantee.

</details>

## What to remember

Optimize cost per successful outcome under explicit service constraints. Validate savings against comparable demand.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/cost-optimization/)
