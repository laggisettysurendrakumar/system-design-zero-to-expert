# API pagination

[Previous lesson](18-api-versioning.md) · [Module index](README.md)

**Learning goal** · Choose a stable ordering and predict exactly which bookings appear when the list changes between pages.

**Before you begin** · Review [API versioning](18-api-versioning.md). A sort key determines the position of a row in a list.

## What it means

**Pagination** divides an ordered collection into bounded pages. The client requests one page and uses information about its position to request another. **Offset pagination** skips a number of rows. **Keyset pagination** resumes after the last item’s ordering values. A **cursor** is a continuation marker supplied to the client and can carry those values.

## Why it matters

Large collections take time and memory to produce, transfer and display. Pages bound the work per request and let users stop when they have enough data. Choosing a stable order and continuation rule matters because records may arrive or disappear while someone is browsing.

## Apply the concept

**How can a buyer browse holds while new holds arrive?**

Order by created_at DESC, id DESC. For the next page select rows whose timestamp is older, or whose timestamp matches and ID is smaller. Filter by tenant on every query and index tenant, created_at and id in compatible order. Encode the boundary into an opaque cursor and bind it to filters. Treat cursor validity and caller authorization as separate checks.

## A new booking arrives during scrolling

Mira opens a list of bookings sorted by creation time and then booking ID, both descending. The time values below are synthetic minutes. The database can assign the same minute to many records. Use the unique ID to settle ties.

1. The ordered rows are (12, 9), (12, 8), (12, 7), (11, 6). The first page returns IDs 9 and 8. Save the pair (12, 8).
2. A new booking (13, 10) appears at the front. The visible order becomes 10, 9, 8, 7, 6.
3. Skipping two positions now returns 8 and 7. The buyer sees 8 again. A timestamp-only boundary below 12 skips 7 entirely.
4. Compare both keys with the saved boundary. The next two rows are 7 and 6. Offer a separate refresh for newly arrived bookings.

```mermaid
flowchart TD
    A[First page 9 and 8] --> B[Insert 10 at the front]
    B --> C{Continuation rule}
    C -->|Skip two| O[8 and 7]
    C -->|Earlier minute only| T[6]
    C -->|Earlier pair| K[7 and 6]
```

A page of 25 records at 800 bytes each carries about 20 KB of row data. A full list of 50,000 would carry 40 MB. With a deep offset, a database may still visit many preceding index entries to return that small page. Check the execution plan and actual rows examined. A composite index matching the account filter and ordered pair can let the database start near the boundary.

A cursor should belong to the same user, filter and order. Recheck permissions for every page. If its format expires during a deployment, return a documented restart instruction and let the client refresh. For a legal or accounting export, use a defined snapshot so updates and deletions cannot silently change the result while pages are being read.

## Try it yourself · Delete the item that supplied the cursor

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
rows = [(12, 9), (12, 8), (12, 7), (11, 6)]
boundary = rows[1]
rows.insert(0, (13, 10))
print([item for _, item in rows[2:4]])
rows.remove(boundary)
page = [row for row in rows if row < boundary][:2]
print(page)
assert page == [(12, 7), (11, 6)]
```

<details>
<summary>Expected output and what to change</summary>

```text
[8, 7]
[(12, 7), (11, 6)]
```

Python compares tuples from left to right. The saved pair still separates older rows even after its original record disappears. Change the comparison to use just the first element and watch the assertion catch the omitted booking.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md).** Inspect how the query filters by customer and orders by time. Predict the effect of adding the ID as a final ordering field and compare that with the SQLite pagination exercise linked below.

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

## Design review

**Can a cursor support jumping directly to page 800?**

<details>
<summary>Worked answer</summary>

A simple cursor needs the preceding boundary. If arbitrary jumps matter, consider offset paging for smaller lists or stored boundaries for stable datasets. Each comes with maintenance or query cost.

</details>

**What if a booking’s status changes between pages?**

<details>
<summary>Worked answer</summary>

A status filter can add or remove rows. Explain whether the user is browsing a live list or a frozen report. A deterministic order alone cannot enforce snapshot semantics.

</details>

## What to remember

Use a unique tie breaker, keep the complete boundary and specify what happens when the collection changes.

[Continue to API security](20-api-security.md)

[Run the pagination experiment](../hands-on-labs/pagination/README.md) · [Primary reading](https://google.aip.dev/158)
