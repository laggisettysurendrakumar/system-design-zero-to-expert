# GraphQL

[Previous lesson](06-rest-apis.md) · [Module index](README.md)

**Design question** · How can a mobile seat map request less data?

A GraphQL schema describes types and the fields clients may select. A query selecting event title and seat price can avoid downloading descriptions and images. A resolver is the server function that supplies a field. One client request can still cause many database calls.

## Follow the request

Suppose one resolver loads 50 seats and each seat resolver loads its section. A naive implementation performs 51 queries, even if there are only three sections. Collect distinct section IDs within this request, load them in a batch and map results back in field order. Keep authorization checks on fields and objects even when several root queries reach them.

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
