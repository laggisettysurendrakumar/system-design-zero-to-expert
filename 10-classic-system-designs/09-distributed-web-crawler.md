# Distributed Web Crawler

[Previous case](08-search-engine.md) · [Case index](README.md) · [Next case](10-ride-hailing-system.md)

**Before you start.** Understand queues, time-based scheduling and a bounded set of permitted documents.

**Learning objective.** Schedule approved documentation updates fairly and stop work when permission changes.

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

## High-level design (HLD)

For this design the input is a closed inventory of approved documentation. A policy service records allowed scope, host limits and revocations. A scheduler selects eligible work by host and ready time. Workers process permitted documents, store versioned results and pass approved text to a search index. Keep permission decisions separate from queue delivery because permission can change while a job waits. The exercise uses synthetic labels and makes no network requests.

```mermaid
flowchart TD
  A["Approved document inventory"] --> B["Policy-aware scheduler"]
  B --> C["Host policy and next eligible time"]
  B --> D["Bounded work queue"]
  D --> E["Document processor"]
  E --> F["Versioned content store"]
```

## Low-level design (LLD) and data model

Store Source(id, approvalVersion, state, cadence), Work(sourceId, documentId, nextEligible, status) and Result(documentId, contentVersion, observedAt). Recheck that the queued approval version remains current before processing. Reserve a host slot atomically across workers so two workers cannot spend the same allowance. A revoked source remains paused. Record the reason and remove affected downstream material according to its retention agreement. A retry never extends the original scope.

## Cinema walkthrough

1. A cinema owns its venue guides and explicitly approves a set of pages for its help index. Assign each site a schedule and a named owner.
2. A venue closes temporarily and withdraws permission. Cancel pending processing for its guides and suppress their search results.
3. After a new approval, issue fresh jobs under the new policy version. Old jobs cannot authorize themselves by remaining in the queue.

**Compare another domain.** A university indexes public departmental handbooks from participating departments. An uploaded document bundle may be enough for small departments. Prefer that simpler path where regular online collection is unnecessary.

## Cost model and scaling stages

At the stated ceiling of 100 approved documents per second, ten minutes yield at most 60,000 responses. At 30 kB each that is 1.8 GB before overhead. If only 40 sources are eligible, the ceiling drops to 24,000 responses. At an illustrative 0.10 units per thousand processing tasks, that smaller run costs 2.4 units.

1. **Start.** Use a curated inventory, one scheduler and a small local processing pool.
2. **Scale.** Partition scheduling by source when queue age rises. Add processors only within the approved limits.
3. **Recover.** On policy uncertainty pause affected sources, retain the audit trail and resume only after confirming current authorization and downstream removal status.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
policy = {"cinema":(3,True),"venue":(5,False)}
jobs = [("cinema",2),("cinema",3),("venue",5)]
print([job for job in jobs if policy.get(job[0])==(job[1],True)])
```

Expected output

```text
[('cinema', 3)]
```

One job has an obsolete approval and another refers to a paused source. Only the current permitted job remains. Lab 12 illustrates queue acknowledgments. Explain why a broker accepting a job cannot establish permission to process it later.

## Tradeoffs and production signals

Prefer incremental rechecking of known changed pages to indiscriminate fetching. Limit stored content, response size and scope. Test scheduling with local fixture sites and synthetic errors, not unexpected external targets. A robots file expresses crawler rules; it is not authorization to bypass access restrictions.

## Practice

Ten workers each independently enforce one request/s per host. Does this satisfy the service owner's one request/s cap?

<details>
<summary>Worked answer</summary>

No. Together they can send ten. Coordinate per-host scheduling across workers or assign each host to one authoritative rate controller, and keep the aggregate observed load within permission.

</details>

## Interview scenario

Why can queue age increase while processors sit idle?

<details>
<summary>Worked answer</summary>

The oldest work may be ineligible because of timing or permission limits. Measure eligible backlog separately. More workers cannot change a source’s agreed limits. Investigate scheduling fairness and offer owner-provided exports when appropriate.

</details>

## What to remember

Treat authorization and cadence as live constraints. Distinguish waiting for permission from insufficient processing capacity.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Further reading](https://www.rfc-editor.org/rfc/rfc9309.html)
