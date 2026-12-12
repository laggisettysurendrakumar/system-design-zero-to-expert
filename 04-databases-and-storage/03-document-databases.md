# Document Databases

[Previous lesson](02-relational-databases.md) · [Module index](README.md) · [Next lesson](04-key-value-databases.md)

**Before you start.** Recognize nested JSON fields and arrays.

**Learning objective.** Decide what belongs in one document and detect a stale edit before it overwrites newer data.

## What it means

A **document database** stores records as structured documents, commonly with fields, lists, and nested objects. A **collection** groups documents of a related kind. **Embedding** keeps related information inside one document; **referencing** stores an ID that points to another document.

## Why it matters

A document can match what a screen typically reads. An event page might need title, venue, schedule, and performer names together. Fetching one document can be convenient, but putting everything in it can make independent updates and large lists harder to manage.

## Everyday analogy

A travel folder holds tickets, the hotel address, and a packing list. It is easy to take the whole folder. If every traveler copies the same hotel details, a change can leave old copies around. A database can validate the folder's shape, but it doesn't decide which copies must be updated.

## Follow a booking request

1. Put bounded display data, such as a small selected cast list or show metadata, in an event document.
2. Keep fast-changing holds and unbounded activity in separate records, with a stable event reference. Don't build a single growing array containing every hold for a popular concert.
3. Distinguish authoritative fields from copies. For example, a projected display count can lag, but the final hold operation reads and updates the authoritative seat state.
4. Prefer operations that can update related fields together when possible. Verify exactly what the database makes atomic: a single MongoDB document write is atomic, while separate documents require additional coordination when they must change together.

## Worked example

A concert starts with 5,000 seats and could accumulate 50,000 hold attempts. Embedding a summary and the venue in one document helps the event page, but embedding every attempt makes that same document a hotspot and grows it on every request. Store attempts by event or seat as separate records, index the important lookups, and compute a compact summary only if readers need it.

## How large should a cinema event become?

At 200 bytes per attempt, the concert’s 50,000 attempts add about 10 MB before encoding overhead. A page needing only 2 kB of display fields would retrieve roughly 5,000 times that useful payload if it fetched the whole history each time. Field selection can reduce network traffic. It does little to separate writers competing to edit the same record.

Give the cinema event a stable ID, title, bounded cast list and version. Store each attempt separately with event ID, seat, time and attempt ID. An index on event and time helps a support agent page through recent attempts. A version check on the event prevents a stale editor from silently replacing an updated title. A seat claim needs its own conflict rule because the event version cannot protect independent attempt records.

**Food delivery.** Copy the delivery address into an order when it is placed. A later profile change should leave the original destination intact. By contrast, a restaurant’s current opening hours belong in a maintained restaurant record. A copied schedule can mislead customers unless updates propagate. Decide whether a field describes history or current truth before embedding it.

```mermaid
flowchart TD
A[Choose a field] --> B{Historical snapshot?}
B -->|Yes| C[Embed bounded copy]
B -->|No| D{Grows without limit?}
D -->|Yes| E[Separate records by event]
D -->|No| F{Edited with parent?}
F -->|Yes| G[Embed with version check]
F -->|No| H[Reference current owner]
```

## Experiment — Reject a stale event edit

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
event = {"title": "Premiere", "room": 1, "version": 3}
def edit(expected, patch):
    if event["version"] != expected:
        return False
    event.update(patch)
    event["version"] += 1
    return True

print(edit(3, {"room": 2}))
print(edit(3, {"title": "Preview"}))
print(edit(4, {"title": "Preview"}))
print(event["room"], event["title"], event["version"])
```

Expected output

```text
True
False
True
2 Preview 5
```

Both editors originally saw version three. The title editor must reload version four and check that the room change is compatible before retrying. If both edited the same field, request a decision instead of blindly replaying. A real store must match the version and update fields in one atomic operation. The dictionary models the sequence only.

**[C# lab](../hands-on-labs/csharp/06-redis-caching/README.md)** — Find the public catalog response and its source. Decide which fields could be rebuilt after cache loss. Redis here illustrates a derived copy, not a document database implementation.

## Design tradeoffs and production signals

Embed when data is small, is read together, and has the same lifecycle. Reference when independently updated, shared, or potentially unbounded. Flexibility is not “no schema”: define validation and migrations, and decide which fields readers can assume are present. Monitor document size, write contention, query latency, and how long derived data stays behind its source.

## Practice

An event page copies venue accessibility details into 300 event documents. A lift closes. Which design issue must the team address?

<details>
<summary>Worked answer</summary>

It needs a clear source of truth and a freshness rule for copies. If visitors need current accessibility information, read it from the venue record or reliably update the copies and observe propagation delay. Fast reads are not worth giving people stale accessibility information.

</details>

## Interview scenarios

1. What if a summary retains only the last 20 attempts at 200 bytes each?
2. A display count is wrong after a worker crash. How do you repair it?

<details>
<summary>Worked answers</summary>

1. The embedded history stays near 4 kB before overhead. Older attempts still need separate storage if audit queries require them. Frequent edits can still cause contention.
2. Recompute from authoritative seat state at a known version, replay later changes once and compare totals. Keep the actual booking decision independent of the display count during repair.

</details>

## Key takeaways

Embed bounded information that belongs together. Separate growing histories and make stale edits visible to the caller.

## References

[Primary reading](https://www.mongodb.com/docs/manual/data-modeling/best-practices/)
