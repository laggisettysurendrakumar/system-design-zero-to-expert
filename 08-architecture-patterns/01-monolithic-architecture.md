# Monolithic Architecture

[Module index](README.md) · [Next lesson](02-modular-monolith.md)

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

## Design tradeoffs and production signals

Start here when ownership is clear, coordinated releases are cheap, and no part needs its own failure boundary. Use modules, tests and clear dependency direction. Monitor shared CPU, pools, database pressure, and how often unrelated changes must be deployed together.

## Practice

A team says its monolith cannot scale horizontally. What would you check before agreeing?

<details>
<summary>Worked answer</summary>

Check instance-local state, shared database capacity and background-job ownership. If requests can go to any instance and resources allow it, running several copies is entirely possible.

</details>

[Primary reading](https://martinfowler.com/bliki/MonolithFirst.html)
