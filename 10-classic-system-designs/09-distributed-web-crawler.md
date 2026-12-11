# Distributed Web Crawler

[Previous case](08-search-engine.md) · [Case index](README.md) · [Next case](10-ride-hailing-system.md)

## What we are building

A crawler fetches pages to create an index or check links. A distributed crawler spreads permitted work among several workers while limiting requests per site. Use only a site inventory you're authorized to crawl; this exercise does not require touching real sites.

## Scope and promises

Support scheduled discovery for owned or explicitly permitted public documentation, respect robots directives and agreed limits, and stop on revocation or persistent denial. Assume 100 approved hosts and a consented cap of one request per second per host; scope is HTML links, not logged-in or interactive content.

## Size the first version

The theoretical cap is 100 requests/s with all hosts ready. At 30 KB of compressed data per response, that is about 3 MB/s before overhead. If permissions and per-host rates allow less, that's the real cap. More workers cannot justify exceeding it.

## API and stored state

Store allowed host rules, canonical URL, per-host ready time, last status and bounded retry state. A scheduler assigns a host-limited job. A worker reads vetted HTML, outputs extracted allowed links and writes a stable content/result ID for indexing.

## Follow the request

1. Seed only authorized hosts and verify applicable rules, using an identifiable crawler identity and contact information where appropriate.
2. Keep per-host budgets and conservative retries; obey removal and stop signals. Verify each redirect destination remains within authorized scope before fetching it.
3. Parse inert content and queue only permitted, canonicalized URLs. Deduplicate URLs and detect repeated content.
4. Feed approved text into search and remove copies when scope or source policy changes.

## Failure and recovery

A host changes its policy or starts returning errors. Pause the host rather than increasing concurrency or trying alternate identities. Preserve a timestamped reason, verify renewed permission before resuming, and process required removals. Monitor per-host rate, errors, queue age, and duplicate crawl work.

## Tradeoffs and production signals

Prefer incremental rechecking of known changed pages to indiscriminate fetching. Limit stored content, response size and scope. Test scheduling with local fixture sites and synthetic errors, not unexpected external targets. A robots file expresses crawler rules; it is not authorization to bypass access restrictions.

## Practice

Ten workers each independently enforce one request/s per host. Does this satisfy the service owner's one request/s cap?

<details>
<summary>Worked answer</summary>

No. Together they can send ten. Coordinate per-host scheduling across workers or assign each host to one authoritative rate controller, and keep the aggregate observed load within permission.

</details>

[Further reading](https://www.rfc-editor.org/rfc/rfc9309.html)
