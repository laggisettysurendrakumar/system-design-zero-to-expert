# GraphQL

[Previous lesson](06-rest-apis.md) · [Module index](README.md)

**Design question** · How can a mobile seat map request less data?

A GraphQL schema describes types and the fields clients may select. A query selecting event title and seat price can avoid downloading descriptions and images. A resolver is the server function that supplies a field. One client request can still cause many database calls.

## Follow the request

Suppose one resolver loads 50 seats and each seat resolver loads its section. A naive implementation performs 51 queries, even if there are only three sections. Collect distinct section IDs within this request, load them in a batch and map results back in field order. Keep authorization checks on fields and objects even when several root queries reach them.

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

[Primary reading](https://graphql.org/learn/queries/)
