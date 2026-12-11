# API pagination

[Previous lesson](18-api-versioning.md) · [Module index](README.md)

**Design question** · How can a buyer browse holds while new holds arrive?

Offset pagination skips a count of rows. Inserts before the offset can repeat or skip entries. Keyset pagination continues after the ordering values of the last returned row. A unique tiebreaker gives equal timestamps a deterministic order.

## Follow the request

Order by created_at DESC, id DESC. For the next page select rows whose timestamp is older, or whose timestamp matches and ID is smaller. Filter by tenant on every query and index tenant, created_at and id in compatible order. Encode the boundary into an opaque cursor and bind it to filters. Treat cursor validity and caller authorization as separate checks.

## Practice

Rows at time 10 have IDs 9, 8 and 7. Time 9 has ID 6. Page size is two. A new ID 10 arrives at time 10 after page one. Predict page two.

<details>
<summary>Worked answer</summary>

The boundary is (10,8). Page two yields (10,7) and (9,6). A strict timestamp-only predicate would skip ID 7. Newly inserted rows ahead of the boundary appear on a refresh.

</details>

## Interview follow-up

Does this guarantee a stable snapshot?

<details>
<summary>Compare your reasoning</summary>

Only for a suitable data model or explicit snapshot boundary. Mutating sort keys can move an existing row across a cursor. Use immutable ordering keys or a documented snapshot scheme.

</details>

[Run the pagination experiment](../hands-on-labs/pagination/README.md) · [Primary reading](https://google.aip.dev/158)
