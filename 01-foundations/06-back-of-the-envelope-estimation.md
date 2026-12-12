# Back-of-the-envelope estimation

[Previous reading](../01-foundations/05-pacelc-and-architectural-trade-offs.md) · [Module](README.md)

**Learning goal** · Turn user counts into traffic and storage estimates, then identify the assumption most likely to break your design.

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
flowchart TD
    D[14 million requests per day] --> P[600000 during launch]
    D --> O[13.4 million outside launch]
    P --> T{Arrival interval}
    T -->|120 seconds| A[5000 per second]
    T -->|30 seconds| B[20000 per second]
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

## Reconcile a forecast with a burst

The original estimate uses 14 million requests per day. The launch team expects 600,000 of them during a two-minute announcement. These are part of the same day. Counting them again would inflate daily storage and network estimates.

| Interval | Requests | Seconds | Average within interval |
| --- | ---: | ---: | ---: |
| Announcement | 600,000 | 120 | 5,000/s |
| Rest of day | 13,400,000 | 86,280 | About 155.3/s |
| Whole day | 14,000,000 | 86,400 | About 162/s |

The announcement needs roughly 31 times the daily average. If the same buyers arrive in 30 seconds, the burst rises to 20,000/s even though total traffic stays fixed. If each response contains 8,000 bytes, those two bursts require 320 and 1,280 megabits per second of outgoing payload respectively.

Before choosing a machine, ask for the shortest trustworthy traffic interval. A five-minute graph may average the entire launch into a harmless-looking point. Keep a range for the unknown interval and test the expensive end first.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
def peak_mbps(requests, seconds, response_bytes):
    return requests / seconds * response_bytes * 8 / 1_000_000

rates = [peak_mbps(600_000, seconds, 8_000) for seconds in (120, 30)]
assert rates == [320, 1280]
print(rates)
```

<details>
<summary>Expected result and experiment</summary>

```text
[320.0, 1280.0]
```

Double the response size. Both bandwidth figures double while request rates stay fixed. This model assumes the same payload for every response and excludes protocol overhead.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/23-k6-load-testing/README.md).** Compare the assumed arrival pattern with the workload generated by the lab. Record observed throughput separately from configured demand.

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

## Design review

**How can a cache change the estimate?**

<details>
<summary>Worked answer</summary>

Separate client traffic from origin traffic. If the edge serves 90% of requests locally, a 5,000/s client burst sends about 500/s to the origin under a stable hit ratio. The edge still delivers all client bytes.

</details>

**What if all buyers request a newly released item?**

<details>
<summary>Worked answer</summary>

A cold cache can miss simultaneously across many workers. Measure the first seconds after publication and test the origin with a much lower hit ratio.

</details>

[Continue to Functional and non-functional requirements](07-functional-and-non-functional-requirements.md)

[Further reading · Addressing cascading failures](https://sre.google/sre-book/addressing-cascading-failures/)
