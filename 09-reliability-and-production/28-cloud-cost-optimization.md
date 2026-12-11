# Cloud Cost Optimization

[Previous lesson](27-infrastructure-as-code.md) · [Module index](README.md) · [Next module](../10-classic-system-designs/README.md)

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

## Design tradeoffs and production signals

Keep backup, failover and secure operations requirements visible. Account for risk from commitments, data transfer and projected growth. Monitor cost per unit plus service-level measures, budget alerts and tag coverage. Verify current rates before making any purchase decision.

## Practice

Autoscaling shows some capacity idle overnight. Is removing every idle instance necessarily a win?

<details>
<summary>Worked answer</summary>

No. It may reserve recovery capacity or absorb rapid bursts. Compare demand patterns, startup time, failure headroom and measured service impact before reducing it.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/well-architected/cost-optimization/)
