# System Design · Zero to Expert

[MIT license](LICENSE) · [Coverage](ROADMAP.md) · [24-week plan](STUDY-PLAN.md) · [Build and review status](PROGRESS.md)

A concert opens for booking at 10 AM. By 10:01 thousands of people have selected the same seats. Which promises can the system keep when the database slows down? Start with one request, follow its costs and decide where correctness matters.

**All 208 roadmap topics have first-edition material.** Supplemental labs and capstones are still in progress. Basic programming and arithmetic are enough to start. Begin with [the booking service](01-foundations/01-scalability-availability-and-reliability.md), then run the [capacity experiment](hands-on-labs/capacity/README.md). Experienced developers can start with [the partition exercise](01-foundations/04-cap-theorem.md) and challenge the assumptions.

## Course map

1. [Foundations](01-foundations/README.md) · 11 topics
2. [Networking & APIs](02-networking-and-apis/README.md) · 21 topics
3. [Traffic & Delivery](03-traffic-and-delivery/README.md) · 17 topics
4. [Databases & Storage](04-databases-and-storage/README.md) · 24 topics
5. [Caching](05-caching/README.md) · 22 topics
6. [Distributed Systems](06-distributed-systems/README.md) · 24 topics
7. [Messaging & Async](07-messaging-and-async/README.md) · 20 topics
8. [Architecture Patterns](08-architecture-patterns/README.md) · 21 topics
9. [Reliability & Production](09-reliability-and-production/README.md) · 28 topics
10. [Classic System Designs](10-classic-system-designs/README.md) · 20 topics

## Practice paths

- **Builder** · Model load, trace a request and implement a small API. The planned implementation track uses C#, ASP.NET Core, Entity Framework Core, PostgreSQL, SQL Server, Redis, messaging and Docker Compose.
- **Operator** · Reproduce a slowdown, instrument it and rehearse recovery. Later labs add Kubernetes, Terraform and Azure.
- **Interview candidate** · Use the [design review](interview-preparation/README.md) and [case worksheet](templates/design.md). The final module contains 11 roadmap designs and nine extensions. All company-inspired designs are hypothetical.

[Lab sequence](hands-on-labs/README.md) · [Capstone briefs](capstone-projects/README.md) · [Glossary](GLOSSARY.md) · [Contributing](CONTRIBUTING.md)

The module sequence credits Neo Kim’s *System Design — Ultimate Roadmap*. Examples and exercises are original. [Reading list](resources/README.md)
