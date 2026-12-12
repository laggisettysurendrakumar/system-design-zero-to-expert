# Monolithic Architecture

[Module index](README.md) · [Next lesson](02-modular-monolith.md)

**Before you start.** Distinguish a running process from a deployment package.

**Learning objective.** Decide when a single deployment is sufficient and where it shares risk.

## What it means

A **monolith** is an application released as one deployable unit. Its parts can be well organized, and several copies of the application can run behind a load balancer. “One deployment” does not mean “one machine” or “one file.”

## Why it matters

A single deployment often gives a small team simpler releases, debugging, and local data transactions. The same boundary means a change or failure in one part can affect the rest.

## Everyday analogy

A cinema with one building has the ticket desk, snacks, and cleaning staff under one roof. They can cooperate easily, but a power outage or building closure affects everyone. More copies of the same building are possible.

## Follow a booking request

1. Catalog and seat-hold modules run in the same application process.
2. The seat module calls its code directly and uses a single database transaction for the reservation invariant.
3. Several stateless instances run the same release. The balancer spreads work, but a slow report can still consume resources in every instance.
4. Isolate expensive work with a separate worker pool or move it out only if measurements justify a new deployment boundary.

## Worked example

The app scales from 4 to 8 instances during a launch. That doubles application capacity only if shared dependencies can keep up. If the database was already the bottleneck, demand may increase contention even though request processing has more instances.

## Decision walkthrough — Release cinema application

A cinema releases catalog search and checkout together. A method call between them needs no internal network retry. A local database transaction can protect related writes if they use the same transaction. But a poster rendering loop can consume CPU that checkout needs. If each instance handles 150 mixed requests per second, 400 requests per second need at least three under the tested mix. Losing one leaves capacity for only 300. Reserve another instance or reduce optional work before the premiere.

```mermaid
flowchart TD
  A["Release cinema application"] --> B{"Checkout smoke test passes?"}
  B -->|Yes| C["Serve traffic"]
  B -->|No| D["Restore compatible build"]
  D --> E{"Checks pass after rollback?"}
  E -->|Yes| C
  E -->|No| F["Keep traffic on healthy instances"]
```

**A second domain.** A small library deploys loans and returns together. The same release can update borrowing rules consistently. An expensive annual report can run in a separate worker without splitting the entire library into services.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for replicas in [3,4]:
    surviving = (replicas-1)*150
    print(surviving,surviving>=400,end=" ")
```

Expected output

```text
300 False 450 True
```

A single deployable unit can run on multiple machines. This assumes a shared database can support them. Compare Lab 20’s separate containers with the failure boundary when both functions share a process.

## Design tradeoffs and production signals

Start here when ownership is clear, coordinated releases are cheap, and no part needs its own failure boundary. Use modules, tests and clear dependency direction. Monitor shared CPU, pools, database pressure, and how often unrelated changes must be deployed together.

## Practice

A team says its monolith cannot scale horizontally. What would you check before agreeing?

<details>
<summary>Worked answer</summary>

Check instance-local state, shared database capacity and background-job ownership. If requests can go to any instance and resources allow it, running several copies is entirely possible.

</details>

## Interview scenario

Would splitting catalog search fix a database lock on A12?

<details>
<summary>Worked answer</summary>

The lock remains at the seat owner. Trace actual waits before changing deployment boundaries. An extraction can help isolate CPU without solving inventory contention.

</details>

## What to remember

Count deployments separately from running instances. Measure which shared resource actually fails.

## Further reading and practice

[C# lab — docker microservices](../hands-on-labs/csharp/20-docker-microservices/README.md)

[Primary reading](https://martinfowler.com/bliki/MonolithFirst.html)
