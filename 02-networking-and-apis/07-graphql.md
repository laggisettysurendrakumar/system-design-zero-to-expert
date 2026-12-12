# GraphQL

[Previous lesson](06-rest-apis.md) · [Module index](README.md)

**Learning goal** · Read a field selection, find the hidden cost of nested data and preserve result order when batching.

**Before you begin** · A list contains ordered items. A dictionary lets you look up a value by a key. Recall how an HTTP request can trigger several internal operations.

## What it means

**GraphQL** is a language for requesting data from an API and a set of rules for executing those requests. The server publishes a **schema** describing types, fields and relationships. A client names the fields it wants in a **query**. The server obtains their values through functions called **resolvers** and returns data shaped like the selection.

## Why it matters

Different screens often need different parts of the same data. Field selection lets them share a contract and request only the details they use. It also gives the server a responsibility to bound how much work a selection can cause behind the scenes.

## Apply the concept

**How can a mobile seat map request less data?**

A query selecting event title and seat price can avoid downloading descriptions and images. One client request can still cause many database calls.

Suppose one resolver loads 50 seats and each seat resolver loads its section. A naive implementation performs 51 queries, even if there are only three sections. Collect distinct section IDs within this request, load them in a batch and map results back in field order. Keep authorization checks on fields and objects even when several root queries reach them.

## One seat map, three sections

Mira’s phone needs six seat labels and their section names. The cinema exposes a seats field with a bounded page size. In this illustrative schema, section is nullable so a missing section can be represented without losing the entire seat list.

```graphql
query SeatMap {
  seats(first: 6) {
    label
    section { name }
  }
}
```

1. Read the seats in display order. Suppose the section IDs arrive as B, A, B, C, A, B.
2. Gather the distinct IDs for this request. The database may return rows in order A, B, C.
3. Build a dictionary by section ID. Walk the original six seats in order and find the section for each one. Matching by list position would give the first seat the wrong name.
4. If C is missing, preserve the fourth seat and return a null section under this contract. If resolving C raised an execution error, inspect the error path to distinguish a failed lookup from a legitimately absent relationship.

```mermaid
sequenceDiagram
    participant M as Mobile app
    participant G as GraphQL service
    participant D as Database
    M->>G: Six labels and section names
    G->>D: Read six seat rows
    D-->>G: B A B C A B
    G->>D: Fetch permitted sections A B C
    D-->>G: Rows keyed by section ID
    G->>G: Rebuild original display order
    G-->>M: Six seat objects
```

If each sequential database call costs 4 ms, a seat query followed by six individual section reads costs about 28 ms. One seat query and one batch cost about 8 ms under the same fixed-cost assumption. At 100 page loads per second the call count falls from 700 to 200. Larger queries may take longer, so measure duration and rows examined before projecting a latency improvement.

A request-local cache can reuse section data safely within the same permission context. A cross-request cache must account for the viewer, tenant and visibility policy. If a screen requests hundreds of nested lists, bound the work at each level. Ten shows with 100 seats and five prices per seat can produce 5,000 price entries despite a small top-level limit.

## Try it yourself · Reassemble a batch with a missing row

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
seats = ["B", "A", "B", "C", "A", "B"]
sections = {"A": "Front", "B": "Balcony"}
keys = sorted(set(seats))
rows = [(key, sections[key]) for key in keys if key in sections]
by_id = dict(rows)
names = [by_id.get(key) for key in seats]
assert len(names) == len(seats)
assert names[3] is None
print(keys)
print(names)
```

<details>
<summary>Expected output and what to change</summary>

```text
['A', 'B', 'C']
['Balcony', 'Front', 'Balcony', None, 'Front', 'Balcony']
```

Try reversing rows before building the dictionary. The answer stays the same. Add a section for C and update the assertion. This example isolates the resolver’s data mapping without requiring a GraphQL server.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md).** Compare the rows inspected by two query plans. Explain why counting calls alone cannot tell you whether the section batch is efficient.

## Design two screens against one school directory

A phone needs student names and a desktop screen needs the names of their clubs. With GraphQL each screen requests a selection of fields from a typed schema. This example asks for two students. The server must implement the student list and the club relationship behind it.

```graphql
query ClubRoster {
  students(first: 2) {
    name
    club { name }
  }
}
```

Suppose both students belong to the chess club. Loading the club separately for each student means one student-list call and two club calls. Gathering the distinct club IDs can reduce the three database calls to two. Restrict the batch to data the current caller may see. A shared cache of privileged results could otherwise expose another user’s data.

**Make a prediction.** The response is only 200 bytes but a page is slow. Which evidence separates network size from server cost?

<details>
<summary>Compare your reasoning</summary>

Measure resolver duration, database call count and rows scanned. A tiny result can require an expensive search. Then use a bounded page size and compare the batched and unbatched request paths.

</details>

## Practice

Count queries before and after batching. What happens if a section is missing?

<details>
<summary>Worked answer</summary>

One seat query plus one batched section query gives two. The schema’s nullability determines how a missing field affects parent data. Inspect the errors field even when HTTP returns 200.

</details>

## Interview follow-up

How would you budget query cost?

<details>
<summary>Compare your reasoning</summary>

Account for nesting and list cardinality, cap page sizes and time execution. Measure resolver time by operation without storing sensitive query variables.

</details>

## Design review

**Could a single database join be simpler?**

<details>
<summary>Worked answer</summary>

Yes, when seats and sections live in one store and each seat has one section. Compare repeated section bytes and query plans. Batching is particularly useful when the relationship crosses service boundaries.

</details>

**What if the schema declares section non-null and its resolver fails?**

<details>
<summary>Worked answer</summary>

The failure propagates to the nearest nullable parent. Depending on the list and element types, a larger part of the result can disappear. Test one missing section against the exact schema before promising partial results.

</details>

## What to remember

Trace a selection through the actual data accesses. Count calls, bound list growth and reconstruct the requested order before presenting results.

[Next lesson · gRPC](08-grpc.md)

[Primary reading](https://graphql.org/learn/queries/)
