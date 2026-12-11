# Vertical and horizontal scaling

[Previous reading](../01-foundations/01-scalability-availability-and-reliability.md) · [Module](README.md)

## What it means

**Scaling** means changing the resources available to handle work. **Vertical scaling** means giving one machine more capacity, such as more memory or a faster processor. **Horizontal scaling** means running more copies of a service and dividing the work among them. A running copy is called an *instance*.

## Why it matters

A machine can reach a limit while demand keeps growing. The choice depends on what has reached that limit. More memory on one machine helps when one job needs more space. More instances help when independent jobs can run at the same time. If every instance waits for the same shared resource, increasing their number may simply move the queue.

## Apply the concept

**Which resource should we buy when the queue grows?**

A larger oven can bake a larger single loaf. More ovens can bake independent batches. Software also pays for coordination between ovens.

Suppose one application instance handles 150 requests per second within its latency target. A database permits 360 writes per second. If every request writes once, three instances offer 450 requests per second but sustainable throughput cannot exceed 360. A fourth may increase contention.

### Test before expanding

Measure processor use, queue depth, storage wait and database pool wait under a fixed arrival rate. Double one resource. Repeat with the same data and request mix. If requests spend most time waiting for locks on one seat, extra processors provide little relief.

Scale up for a working set that fits comfortably on a larger machine or when splitting state would complicate recovery. Scale out for independent work and rolling maintenance. Include startup time and cache warmup. An instance that accepts traffic before its dependencies are ready can reduce capacity during an emergency.

```mermaid
flowchart LR
    A["Router"] --> B["Independent workers"]
    B --> C["Shared write limit"]
```

## A thumbnail service with one very large photo

A **worker** is a process that takes a job and performs it. Suppose each thumbnail uses one CPU core for two seconds and the jobs are independent. On two cores, two jobs can run together, so the ideal upper bound is one completion per second. Moving to a four-core machine or adding a second two-core machine gives the same ideal bound of two per second. The second machine can also survive the first machine going offline, if both can reach the input files and job queue.

Now change one assumption. A single panorama requires 6 GB of memory and each machine has 4 GB. Adding more 4 GB machines leaves every worker unable to process that job with the current algorithm. A larger machine can fit it. Tiling the image is another design, but now the application must split and combine work.

**Make a prediction.** You have 100 ordinary photos and one panorama. Which measurements would tell you where to spend money?

<details>
<summary>Compare your reasoning</summary>

Record peak memory per job, queue age by job size and time spent reading images. A separate large-memory worker might handle the outlier cheaply. If storage reads dominate all jobs, buying cores misses the limiting resource.

</details>

## Check your reasoning

Only one in four requests now writes. Can four workers sustain 550 requests per second after one fails?

<details>
<summary>Worked solution</summary>

The database sees about 137.5 writes per second. Three workers offer only 450 requests per second. Five total workers would leave four serving 600 under these assumptions.

</details>

## Interview follow-up

Why can adding workers slow the database?

<details>
<summary>Compare your answer</summary>

Each worker may open a new pool of connections. More waiting transactions can hold locks longer and trigger retries. Cap total concurrency and measure completed work.

</details>

[Further reading · Load balancing in the datacenter](https://sre.google/sre-book/load-balancing-datacenter/)
