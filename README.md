# System Design · Zero to Expert

[Start the first lesson](01-foundations/01-scalability-availability-and-reliability.md) · [Browse all topics](ROADMAP.md) · [Follow the 24-week plan](STUDY-PLAN.md) · [Glossary](GLOSSARY.md)

Two people select seat A12 at the same time. Both phones show it as available. How do you make sure only one buyer gets the ticket? What if the payment succeeds but the confirmation never arrives?

Follow a cinema booking from the first request to recovery after a failure. Along the way, you’ll estimate capacity, choose data models, test failure scenarios and explain design trade-offs. Each lesson includes a small Python experiment, a diagram and worked answers.

## Course status

**All 208 numbered lessons in 10 modules are published.** The [chapter checklist](PROGRESS.md) counts 207 upgrades because the opening lesson was the reference for the other 207. The checkmarks show what’s published. Track your own learning with the [study plan](STUDY-PLAN.md).

| What’s available | How to use it |
| --- | --- |
| [188 concept lessons](ROADMAP.md) | Learn one decision at a time across modules 01–09. |
| [20 case studies](10-classic-system-designs/README.md) | Sketch your own design first. Compare architecture, data models, capacity, costs and recovery. |
| [2 standalone Python labs](hands-on-labs/README.md) | Size a service after losing a zone and test pagination while records change. |
| [23 C# labs](hands-on-labs/csharp/README.md) | Build and test individual behaviors with .NET, PostgreSQL, Redis, messaging and other tools. |
| [4 C# capstones](capstone-projects/csharp/README.md) | Combine the lessons in larger projects and rehearse recovery. |

The case studies are hypothetical. Their load and cost figures are teaching assumptions. Independent technical and learner review, more interview answers and cloud comparisons remain open. See [verification and review status](PROGRESS.md) and [GitHub Actions](https://github.com/laggisettysurendrakumar/system-design-zero-to-expert/actions/workflows/checks.yml).

## Your first 30 minutes

Basic programming and arithmetic are enough to begin. You can read on GitHub without installing anything. Use Python 3.9 or newer for the exercise below. The optional C# track uses .NET 10. Check each lab’s prerequisites before installing Docker or other tools.

1. **Read for 10 minutes.** Open [Scalability, availability and reliability](01-foundations/01-scalability-availability-and-reliability.md). Explain how a service could answer quickly and still sell A12 twice.
2. **Experiment for 10 minutes.** Predict what happens when both buyers read “free.” Run the lesson’s Python example, then open its worked explanation. Compare the two ways of claiming a seat.
3. **Change one assumption for 10 minutes.** Open the [capacity lab](hands-on-labs/capacity/README.md). From a local copy of the repository, run the commands below in the repository root. Predict how many workers you’ll need if each worker handles fewer requests.

```bash
python3 hands-on-labs/capacity/size.py
python3 hands-on-labs/capacity/size.py --throughput 90
```

<details>
<summary>Check your capacity result</summary>

The default run gives **10 per zone, 30 total**. At 90 requests per second per worker, the result is **13 per zone, 39 total**. The surviving zones must still handle demand after one zone fails. Adding workers helps with capacity. The seat claim still needs its own correctness rule.

</details>

## Course map

Read in order if system design is new to you. If you already build services, use the question column to find the first decision you want to practice.

| Module | Lessons | Question you’ll learn to answer |
| --- | ---: | --- |
| [01 · Foundations](01-foundations/README.md) | 11 | How much traffic can the system handle after a failure? |
| [02 · Networking & APIs](02-networking-and-apis/README.md) | 21 | What happens between tapping Book and receiving a response? |
| [03 · Traffic & Delivery](03-traffic-and-delivery/README.md) | 17 | How do you handle a sudden rush without overwhelming checkout? |
| [04 · Databases & Storage](04-databases-and-storage/README.md) | 24 | Which constraints and transactions prevent a double booking? |
| [05 · Caching](05-caching/README.md) | 22 | Which information can safely be a few seconds old? |
| [06 · Distributed Systems](06-distributed-systems/README.md) | 24 | What can you promise when servers disagree or lose contact? |
| [07 · Messaging & Async](07-messaging-and-async/README.md) | 20 | How do you handle delayed, missing or repeated messages? |
| [08 · Architecture Patterns](08-architecture-patterns/README.md) | 21 | Which responsibilities belong together and which need isolation? |
| [09 · Reliability & Production](09-reliability-and-production/README.md) | 28 | How do you detect a bad release and recover safely? |
| [10 · Classic System Designs](10-classic-system-designs/README.md) | 20 | Can you defend a complete design under changing requirements? |

## Choose a practice path

- **Build a service.** Start with the [booking REST API](hands-on-labs/csharp/01-rest-api/README.md), test [transaction isolation](hands-on-labs/csharp/09-postgres-transaction-isolation/README.md), then compare your implementation with the [ticket booking case](10-classic-system-designs/13-ticket-booking-system.md).
- **Practice production troubleshooting.** [Trace a request](hands-on-labs/csharp/19-opentelemetry-tracing/README.md), [change a feature flag](hands-on-labs/csharp/22-feature-flags/README.md) and [test under load](hands-on-labs/csharp/23-k6-load-testing/README.md). Record what you expected, what happened and how you verified recovery.
- **Prepare for interviews.** Pick the [URL shortener](10-classic-system-designs/01-url-shortener.md) and fill out the [design worksheet](templates/design.md) before reading the solution. Use the [interview guide](interview-preparation/README.md) to challenge your assumptions. Try the [AI-powered RAG application](10-classic-system-designs/20-rag-application.md) when you’re ready to reason about evidence, permissions and cost.
- **Build a portfolio project.** Choose a [capstone brief](capstone-projects/README.md), write down your decisions and test one failure. Compare your implementation with the [runnable C# projects](capstone-projects/csharp/README.md).

You’re ready to move on when you can redraw the request path, explain one trade-off with numbers and describe what the user sees when a dependency fails.

[Reading list](resources/README.md) · [Contributing](CONTRIBUTING.md) · [MIT license](LICENSE)

The module sequence credits Neo Kim’s *System Design — Ultimate Roadmap*. The examples and exercises are original.
