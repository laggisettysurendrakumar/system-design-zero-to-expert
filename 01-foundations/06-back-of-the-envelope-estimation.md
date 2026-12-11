# Back-of-the-envelope estimation

[Previous reading](../01-foundations/05-pacelc-and-architectural-trade-offs.md) · [Module](README.md)

## What it means

**Back-of-the-envelope estimation** means using explicit assumptions and simple arithmetic to predict the approximate size of a workload. Start with a count you can explain, convert it into work over time, then translate that work into quantities such as bytes stored or bytes sent per second. Keep the unit beside each number so you can check what the result means.

## Why it matters

Early in a design you rarely have complete measurements, yet you still need to know which limits deserve investigation. A rough estimate can reveal that a short burst dominates network demand or that retention dominates storage cost. Writing down assumptions also tells you which real measurements would change your decision.

## Apply the concept

**How large is the launch before we select infrastructure?**

Like stocking a restaurant, count visits, orders per visit and ingredients per order. Digital orders also generate logs, indexes and copies.

### Work from units

Assume one million daily active users, each making 12 reads and two writes. A day has 86,400 seconds. Average traffic is 14 million / 86,400 ≈ 162 requests per second. A tenfold peak gives about 1,620 requests per second. These are hypotheses. A timed sale may concentrate traffic far more sharply.

With 8,000 response bytes per read and 500 per write, daily outbound payload equals 97 billion bytes. Multiply by eight and divide by 86,400 for 8.98 megabits per second on average, or 89.8 at the assumed peak mix. Add protocol overhead and account for images separately.

Two million writes adding 600 bytes each consume 1.2 billion bytes per day. Over 30 days that is 36 decimal gigabytes before indexes. Three complete copies take 108 gigabytes. Backups, transaction logs and free space need their own estimates. Overwriting the same row changes retained size.

A hot set of 200,000 records at 2,000 bytes needs 400 megabytes of payload. With assumed 50% overhead, budget 600 megabytes per full copy and measure actual memory.

```mermaid
flowchart LR
    A["Daily activity"] --> B["Requests per second"]
    B --> C["Resource demand"]
```

## Estimate a photo service on a sheet of paper

Suppose 20,000 people use the app each day. One in four uploads two photos. Each uploaded photo averages 3 MB. Cancel the units as you multiply.

| Step | Calculation | Result |
| --- | --- | --- |
| Uploads per day | 20,000 people/day × 0.25 uploaders/person × 2 photos/uploader | 10,000 photos/day |
| New payload | 10,000 photos/day × 3 MB/photo | 30 GB/day, using decimal units |
| Retained for 30 days | 30 GB/day × 30 days | 900 GB before copies and thumbnails |
| Busiest ten minutes | 20% of 10,000 uploads ÷ 600 seconds | About 3.33 uploads/s |
| Peak ingress | 3.33 uploads/s × 3 MB/upload × 8 bits/byte | About 80 Mb/s of incoming payload |

A daily average spreads uploads across quiet hours. The ten-minute figure answers a different question about the upload link. Both estimates omit protocol overhead and multiple uploads arriving in the same second.

**Make a prediction.** If average image size doubles but people behave the same way, which numbers move?

<details>
<summary>Compare your reasoning</summary>

Upload count and requests per second stay fixed. Incoming payload rate, new bytes per day and retained payload double. Track item count and byte volume separately.

</details>

## Check your reasoning

Half the daily reads arrive in ten minutes. Estimate the read rate and outbound payload rate for that interval.

<details>
<summary>Worked solution</summary>

6 million / 600 = 10,000 reads per second. At 8,000 bytes each this is 80 MB/s or 640 Mb/s. The tenfold peak assumption missed a scheduled burst.

</details>

## Interview follow-up

Which estimate deserves measurement first?

<details>
<summary>Compare your answer</summary>

Measure the busiest short interval and response size distribution. They dominate the difference between this example’s daily average and launch requirements.

</details>

[Further reading · Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
