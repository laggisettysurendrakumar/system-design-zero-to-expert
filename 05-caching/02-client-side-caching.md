# Client-side caching

[Previous lesson](01-why-caching-is-required.md) · [Module index](README.md) · [Next lesson](03-cdn-caching.md)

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

## Design tradeoffs and production signals

In HTTP, `no-cache` permits storage subject to successful validation before reuse; it is not synonymous with `no-store`. Cache instructions tell compliant caches what to do and are not an eraser for all app storage. Measure browser cache behavior, validation rate, bytes, and stale-page incidents. Explicitly invalidate or version application-managed caches when the API shape changes.

## Practice

A public event schedule needs to be checked on every visit, but often hasn't changed. Which tools keep it current without resending the full body every time?

<details>
<summary>Worked answer</summary>

Use a validator such as ETag and a cache policy that requires validation before reuse. An unchanged representation can return 304. Use a different policy if the response must not be stored at all.

</details>

[Primary reading](https://www.rfc-editor.org/rfc/rfc9111.html)
