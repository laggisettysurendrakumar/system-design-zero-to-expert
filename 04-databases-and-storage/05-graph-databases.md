# Graph Databases

[Previous lesson](04-key-value-databases.md) · [Module index](README.md) · [Next lesson](06-wide-column-databases.md)

**Before you start.** Recognize a relationship between two records.

**Learning objective.** Count distinct recommendations and put a work limit on a traversal.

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

## Why six paths can produce only three recommendations

A cinema customer follows three artists. Each appears in two screenings and every screening features two followed artists. That gives six matching paths but only three distinct events. Count the distinct artists per event if multiple matches should improve ranking. Returning the first three paths could fill the page with duplicates.

The larger example above starts with 30 artists. Expanding 20 collaborators each and ten events per collaborator gives about 6,000 additional paths under those averages. A final limit of ten results may still require scoring thousands of candidates. Filter by city and date during expansion where supported, bound the number of neighbors inspected and record how often the budget cuts off a search.

If a celebrity overwhelms the query, fall back to a precomputed list of public screenings. Refresh that list after schedule changes and validate availability at booking. A stale suggestion should never become a guaranteed ticket.

**Course planning.** A student needs two courses that both require algebra. Track visited course IDs so algebra appears once. A cycle in prerequisites is a data problem. Detect a repeated node on the current path and report the cycle instead of repeatedly expanding it.

```mermaid
flowchart TD
A[Followed artists] --> B[Expand performance links]
B --> C{Within work budget?}
C -->|No| D[Use fallback list]
C -->|Yes| E{Eligible screening?}
E -->|Yes| F[Group by event ID]
E -->|No| G[Skip screening]
F --> H[Rank by distinct artists]
```

## Experiment — Rank shared screenings

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
shows = {"A":[1,2], "B":[2,3], "C":[1,3]}
matches = {}
paths = 0
for artist, events in shows.items():
    for event in events:
        paths += 1
        matches.setdefault(event, set()).add(artist)
print(paths, len(matches))
print(sorted((e, len(a)) for e, a in matches.items()))
```

Expected output

```text
6 3
[(1, 2), (2, 2), (3, 2)]
```

The set keeps one vote per artist per event. Add another 2 to A’s list. The path count rises to seven while the votes stay unchanged. The output uses event ID to break the three-way tie.

**[C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md)** — Compare the lab’s ordered customer lookup with finding all outgoing edges for one artist in a relational edge table. Which column would lead that index?

## Design tradeoffs and production signals

A graph model is useful when relationship traversals are central and variable. A simple two-table join or a generated view can still be simpler for a stable report. Watch how many nodes and relationships each query visits, latency by query shape, and memory for intermediate paths. Treat relationships involving a customer's identity as sensitive and filter access as part of the query.

## Practice

A recommendation query gets slow only for artists with millions of followers. Is adding a faster lookup of the artist ID enough?

<details>
<summary>Worked answer</summary>

Probably not. The lookup gets you to the artist quickly, but expanding many edges is the costly part. Filter by direction and relationship type, bound the visit/result set, or precompute a narrower candidate list.

</details>

## Interview scenarios

1. An artist has 100,000 events. Does a two-hop limit bound runtime adequately?
2. Would you introduce a graph database for direct follows alone?

<details>
<summary>Worked answers</summary>

1. Even one hop can inspect 100,000 links. Use indexed eligibility filters, neighbor budgets and a deadline. Measure how many relevant results the cutoff loses.
2. Start with an indexed pair of customer and artist IDs. Compare a graph engine when changing multi-hop queries dominate and representative measurements justify a second store.

</details>

## Key takeaways

Paths measure work. Distinct nodes measure results. Bound both and define how repeated paths affect ranking.

## References

[Primary reading](https://neo4j.com/docs/getting-started/appendix/graphdb-concepts/)
