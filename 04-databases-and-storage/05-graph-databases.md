# Graph Databases

[Previous lesson](04-key-value-databases.md) · [Module index](README.md) · [Next lesson](06-wide-column-databases.md)

## What it means

A **graph database** models things as **nodes** and links between them as **relationships** or edges. Nodes and edges can have properties. A **traversal** follows edges from one node to others to answer a question about connections.

## Why it matters

Some queries depend on several changing relationships, not just one lookup. A booking platform might find events featuring artists a customer follows, plus collaborators connected through prior shows. A graph can express those hops directly.

## Everyday analogy

A rail map shows stations and the connections between them. You can follow lines from one station to another. Unlike a simple rail map, graph edges can carry types, direction, and metadata, and not every possible route is meaningful or authorized.

## Follow a booking request

1. Model customers, artists, and events as nodes. Give edges specific meanings, such as `FOLLOWS`, `COLLABORATED_WITH`, and `PERFORMS_AT`.
2. Find a starting customer by an indexed ID, then follow the allowed edges and discard expired or inaccessible events.
3. Limit the number of hops and the result size; count and remove duplicates where a node can be reached through more than one path.
4. Return suggestions only. Booking still calls the authoritative seat service and checks current availability and entitlement.

## Worked example

If a customer follows 30 artists and each directly matches 10 events, the traversal has up to 300 artist-event paths before deduplication. Adding collaborators with an average of 20 links per artist can multiply the work. A bound on depth alone will not prevent a very popular artist from exploding the result set.

## Design tradeoffs and production signals

A graph model is useful when relationship traversals are central and variable. A simple two-table join or a generated view can still be simpler for a stable report. Watch how many nodes and relationships each query visits, latency by query shape, and memory for intermediate paths. Treat relationships involving a customer's identity as sensitive and filter access as part of the query.

## Practice

A recommendation query gets slow only for artists with millions of followers. Is adding a faster lookup of the artist ID enough?

<details>
<summary>Worked answer</summary>

Probably not. The lookup gets you to the artist quickly, but expanding many edges is the costly part. Filter by direction and relationship type, bound the visit/result set, or precompute a narrower candidate list.

</details>

[Primary reading](https://neo4j.com/docs/getting-started/appendix/graphdb-concepts/)
