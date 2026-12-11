# Observe a duplicate across two pages

Use Python 3 with its built-in SQLite module. From the repository root run `python3 hands-on-labs/pagination/demo.py`. The script creates an in-memory database, reads a page, inserts a newer hold and compares two ways to read the next page.

| Strategy | First page IDs | Second page IDs |
| --- | --- | --- |
| Offset of two rows | 9, 8 | 8, 7 |
| Cursor after time 10 and ID 8 | 9, 8 | 7, 6 |

The assertions also verify tenant B’s hold stays out of both pages. The strict composite boundary keeps ID 7 even though its timestamp equals ID 8’s. Try sorting only by timestamp and explain why no contract then determines the order of those two records.

Read [the SQL setup](pages.sql) and [the two queries](demo.py). This experiment models the order of committed operations in one connection. Concurrent writers, cursor signing, isolation and database-specific query planning need separate tests. Nothing persists after the process exits. If a modified fixture triggers an assertion, compare the committed order with the expected rows before changing the predicate.

[Pagination lesson](../../02-networking-and-apis/19-api-pagination.md)
