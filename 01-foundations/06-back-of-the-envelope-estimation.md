# Back-of-the-envelope estimation

[Previous reading](../01-foundations/05-pacelc-and-architectural-trade-offs.md) · [Module](README.md)

**Design question** · How large is the launch before we select infrastructure?

A rough estimate turns a product description into rates and sizes. Like stocking a restaurant, count visits, orders per visit and ingredients per order. Digital orders also generate logs, indexes and copies.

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
