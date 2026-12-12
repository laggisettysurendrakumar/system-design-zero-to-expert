# Client-side caching

[Previous lesson](01-why-caching-is-required.md) · [Module index](README.md) · [Next lesson](03-cdn-caching.md)

**Before you start.** Recognize HTTP response headers and status codes.

**Learning objective.** Decide when the browser can reuse bytes and when it must ask again.

## What it means

**Client-side caching** keeps a copy on the device or program that made the request, such as a browser's HTTP cache. A **private cache** serves a single user context rather than a shared population. A **validator**, such as an ETag, lets the client ask whether a previously saved representation is still current.

## Why it matters

Reusing a local copy can avoid a slow network request altogether. Validation can avoid resending the whole content when it hasn't changed. But a user's device may hold older information or sensitive data after leaving the page.

## Everyday analogy

A commuter saves a map on their phone. They need no network to reopen it. If the train schedule changes, they need a way to check whether the saved version is up to date. Unlike a map, cached account data may remain visible to another person using the same device profile.

## Follow a booking request

1. For a poster whose URL changes when bytes change, allow a longer freshness lifetime. The browser can reuse a fresh copy without asking the server.
2. For event details that need validation, give the response an ETag and suitable cache directives. A conditional request can carry `If-None-Match`.
3. If the server determines the current ETag matches, it can return `304 Not Modified`, with no representation body. The browser still made a network round trip.
4. For private receipts or authentication-sensitive responses, choose a deliberate policy, commonly `no-store` when copies should not be stored by HTTP caches. Test account switching, back navigation, and any service worker separately.

## Worked example

A schedule is 200 KB. The client checks it with an ETag and receives a 304. It saves nearly all of the response body bytes, but still pays the network round trip and header overhead. A fresh local hit saves both. The right choice depends on how costly outdated schedule information would be.

## Decision walkthrough — Open poster

A cinema poster response allows 60 seconds of freshness. At age 59 the browser can reuse it. At age 60 it can send the stored ETag, a label for the representation, with If-None-Match. A matching 304 response saves the body but still needs a round trip. If the poster changed, return 200 with new bytes and a new validator. For a correction needed immediately, reference a new versioned URL from the updated page.

```mermaid
flowchart TD
  A["Open poster"] --> B{"Still fresh?"}
  B -->|Yes| C["Reuse stored bytes"]
  B -->|No| D["Send conditional request"]
  D --> E{"Received 304?"}
  E -->|Yes| C
  E -->|No| F["Handle new body or error"]
```

**A second domain.** A course portal can reuse a 2 MB diagram for ten visits, saving 18 MB of body transfers after the first download. A personal grade page needs a separate policy that accounts for shared devices.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for age, tag in [(59,1),(60,1),(61,2)]:
    print("local" if age<60 else 304 if tag==1 else 200, end=" ")
```

Expected output

```text
local 304 200
```

Each pair is an independent visit with cached tag 1. A real 304 updates stored response metadata. Inspect the proxy lab’s response headers to determine what reuse the client can actually infer.

## Design tradeoffs and production signals

In HTTP, `no-cache` permits storage subject to successful validation before reuse; it is not synonymous with `no-store`. Cache instructions tell compliant caches what to do and are not an eraser for all app storage. Measure browser cache behavior, validation rate, bytes, and stale-page incidents. Explicitly invalidate or version application-managed caches when the API shape changes.

## Practice

A public event schedule needs to be checked on every visit, but often hasn't changed. Which tools keep it current without resending the full body every time?

<details>
<summary>Worked answer</summary>

Use a validator such as ETag and a cache policy that requires validation before reuse. An unchanged representation can return 304. Use a different policy if the response must not be stored at all.

</details>

## Interview scenario

Does no-cache prevent storage of a private receipt?

<details>
<summary>Worked answer</summary>

It requires validation before reuse. Use no-store for content that must not be retained by HTTP caches and verify the response through the public endpoint.

</details>

## What to remember

Count bytes saved separately from round trips avoided.

## Further reading and practice

[C# lab — reverse proxy](../hands-on-labs/csharp/04-reverse-proxy/README.md)

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
