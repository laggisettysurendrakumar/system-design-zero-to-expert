# API pagination

[Previous lesson](18-api-versioning.md) · [Module index](README.md)

## What it means

**Pagination** divides an ordered collection into bounded pages. The client requests one page and uses information about its position to request another. **Offset pagination** skips a number of rows. **Keyset pagination** resumes after the last item’s ordering values. A **cursor** is a continuation marker supplied to the client and can carry those values.

## Why it matters

Large collections take time and memory to produce, transfer and display. Pages bound the work per request and let users stop when they have enough data. Choosing a stable order and continuation rule matters because records may arrive or disappear while someone is browsing.

## Apply the concept

**How can a buyer browse holds while new holds arrive?**

Order by created_at DESC, id DESC. For the next page select rows whose timestamp is older, or whose timestamp matches and ID is smaller. Filter by tenant on every query and index tenant, created_at and id in compatible order. Encode the boundary into an opaque cursor and bind it to filters. Treat cursor validity and caller authorization as separate checks.

## Page through messages that share a timestamp

A chat export shows newest messages first. At 10:05 three messages arrived, with IDs 23, 22 and 21. At 10:04 there is ID 20. A page size of two means page one contains 23 and 22. To resume, the server needs both the time and the ID of the last item.

| Next-page rule | Result on these rows | Consequence |
| --- | --- | --- |
| Earlier than 10:05 | 20 | Skips 21 |
| At or before 10:05 with no ID boundary | 23, 22 | Repeats page one |
| Earlier time, or same time and ID below 22 | 21, 20 | Continues after the last visible item |

The ordering fields must form a deterministic order. Put tenant and conversation restrictions in the next-page query too. A cursor is a position within an authorized view.

**Make a prediction.** If a moderator deletes message 22 between pages, can the composite boundary still work?

<details>
<summary>Compare your reasoning</summary>

Yes, if the cursor carries the ordering values themselves. Compare remaining rows with (10:05,22). An implementation that must look up the deleted row first needs an explicit recovery strategy.

</details>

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
