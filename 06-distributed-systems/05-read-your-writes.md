# Read-Your-Writes Consistency

[Previous lesson](04-causal-consistency.md) · [Module index](README.md) · [Next lesson](06-quorum.md)

## What it means

**Read-your-writes** means that after you successfully change something, your later reads in the covered session see that change or a valid later version. It need not mean every other customer immediately sees it.

## Why it matters

A buyer who has just reserved a seat expects their booking to appear. Routing every request to a nearby follower can make their own update disappear temporarily, even if the system will eventually converge.

## Everyday analogy

A cashier who wrote your reservation should look at a ledger that already contains it before answering you. The next customer at another branch may still see an older summary. Online, a browser might use a different backend on its next request, so the minimum acceptable version needs to travel with the session.

## Follow a booking request

1. The booking writer commits version 18 and returns a token describing the version its session must observe.
2. The app's next account read includes that expectation.
3. The API uses a sufficiently current replica, waits within a bound, or goes to the writer. It does not overwrite its session notion of progress with an older token.
4. Clarify whether switching devices starts a separate session and whether account-level behavior must be stronger.

## Worked example

A mobile app receives confirmation at version 18, then reads from a region at 17. Sending an invalidation to the app cache and reloading from that same stale region may still show 17. The request needs a version-floor check or an authoritative route.

## Design tradeoffs and production signals

This pattern can avoid making all public reads globally strong. Its cost is occasional longer reads or cross-region hops. Track read-after-write misses, wait time, version-token routing failures, and transitions across login or devices. If the system cannot satisfy the token, report unavailable or pending under the product contract, not an older version as current.

## Practice

Does read-your-writes let you promise another user will immediately see your update?

<details>
<summary>Worked answer</summary>

No, the promise normally covers the writing session. Other readers need their own stated freshness or visibility guarantee.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
