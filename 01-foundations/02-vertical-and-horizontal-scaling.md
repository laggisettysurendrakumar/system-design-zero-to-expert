# Vertical and horizontal scaling

[Previous reading](../01-foundations/01-scalability-availability-and-reliability.md) · [Module](README.md)

**Learning goal** · Predict when one more worker will help and when a shared database will limit every worker.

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
flowchart TD
    R[400 attempts per second] --> A[Worker A]
    R --> B[Worker B]
    R --> C[Worker C]
    A --> D[Database 360 writes per second]
    B --> D
    C --> D
```

## A thumbnail service with one very large photo

A **worker** is a process that takes a job and performs it. Suppose each thumbnail uses one CPU core for two seconds and the jobs are independent. On two cores, two jobs can run together, so the ideal upper bound is one completion per second. Moving to a four-core machine or adding a second two-core machine gives the same ideal bound of two per second. The second machine can also survive the first machine going offline, if both can reach the input files and job queue.

Now change one assumption. A single panorama requires 6 GB of memory and each machine has 4 GB. Adding more 4 GB machines leaves every worker unable to process that job with the current algorithm. A larger machine can fit it. Tiling the image is another design, but now the application must split and combine work.

**Make a prediction.** You have 100 ordinary photos and one panorama. Which measurements would tell you where to spend money?

<details>
<summary>Compare your reasoning</summary>

Record peak memory per job, queue age by job size and time spent reading images. A separate large-memory worker might handle the outlier cheaply. If storage reads dominate all jobs, buying cores misses the limiting resource.

</details>

## Find the point where adding workers stops helping

The cinema expects 400 hold attempts per second. Start with a deliberately simple model. Each worker can process 150 attempts per second. Every attempt needs a write and the database handles 360 writes per second. To finish, an attempt must pass through both stages. The smaller capacity sets the upper bound.

| Workers | Worker capacity/s | Upper bound on completions/s | Unfinished work added each second at 400/s |
| ---: | ---: | ---: | ---: |
| 1 | 150 | 150 | 250 |
| 2 | 300 | 300 | 100 |
| 3 | 450 | 360 | 40 |
| 4 | 600 | 360 | 40 |

The third worker helps by 60 completions per second. The fourth buys room for a worker failure, but the shared write limit still prevents the service from keeping up. With no rejections and enough queue space, 40 unfinished attempts per second become 2,400 in a minute. A real system may reach its latency limit even sooner.

**Change one assumption.** If only half the requests write and reads have spare capacity, the write stage could support 720 total requests per second at that mix. The three workers now constrain throughput. Check the operation mix before spending money on a database upgrade.

## Try it yourself

Save the code as `exercise.py` and run `python3 exercise.py` with Python 3 and its standard library. Predict the printed result before running it.

```python
def ceiling(workers, write_fraction):
    return min(workers * 150, 360 / write_fraction)

assert [ceiling(n, 1) for n in range(1, 5)] == [150, 300, 360, 360]
assert ceiling(3, 0.5) == 450
print(ceiling(4, 1))
```

<details>
<summary>Expected result and experiment</summary>

```text
360.0
```

The expression divides the write budget by writes per request. It assumes a positive fraction, stable costs and perfectly balanced workers. Reduce the worker count by one during a simulated outage and compare both mixes.

</details>

**Connect it to the [implementation lab](../hands-on-labs/csharp/03-nginx-load-balancing/README.md).** Trace which worker receives each request. Equal distribution of request counts can still hide unequal work.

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

## Design review

**If a larger server doubles memory, should it finish twice as many requests?**

<details>
<summary>Worked answer</summary>

Only when memory pressure actually limits the original workload. Measure paging and time spent waiting for storage, then repeat the same arrival pattern. A lock on one seat can keep both configurations equally slow.

</details>

**How could adding a worker make a rollout less reliable?**

<details>
<summary>Worked answer</summary>

Each new worker may open a full connection pool before the old worker stops. Budget connections for the temporary overlap, limit startup concurrency and watch acquisition time during deployment.

</details>

[Continue to Latency and throughput](03-latency-and-throughput.md)

[Further reading · Load balancing in the datacenter](https://sre.google/sre-book/load-balancing-datacenter/)
