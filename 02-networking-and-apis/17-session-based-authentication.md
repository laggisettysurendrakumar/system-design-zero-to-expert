# Session-based authentication

[Previous lesson](16-openid-connect.md) · [Module index](README.md)

**Learning goal** · Calculate the effective session deadline and explain how logout affects another worker.

**Before you begin** · Read [OpenID Connect](16-openid-connect.md). A session is the server’s record of a browser’s signed-in state.

## What it means

**Session-based authentication** lets a server remember a successful sign-in across requests. It keeps a **session**, a record linking an identifier to a user and an expiry. A browser typically stores the random identifier in a cookie and sends it on subsequent requests. The server looks up the record before treating the caller as signed in.

## Why it matters

Individual HTTP requests do not carry a memory of earlier exchanges. A session provides continuity so the user can move between pages without entering credentials each time. Keeping the record on the server also allows logout to invalidate it, provided every worker consults the same session state.

## Apply the concept

**How can a signed-in browser survive an application restart?**

Rotate the identifier after login and privilege changes. Use HTTPS, Secure, HttpOnly and a suitable SameSite policy. Protect state-changing requests against cross-site request forgery using the application’s framework protections. Apply idle and absolute expiry. On logout invalidate the server record and expire the cookie.

## A checkout continues on a different worker

The cinema lets buyers stay signed in for at most 60 minutes and permits 15 minutes between deliberate interactions. The server uses the earlier deadline. For this example, an action exactly at expiry requires a new sign-in. Background seat-map refreshes do not extend the idle window.

1. At 10:00 worker A creates a session. The browser receives a cookie identifying that session. The store records the creation time and last meaningful action.
2. At 10:12 worker B looks up the same session. Mira chooses a seat. The idle deadline moves to 10:27. The absolute deadline stays at 11:00.
3. At 10:24 a background refresh reads the map. It leaves the last meaningful action unchanged.
4. At 10:27 Mira presses Pay. The server requires sign-in again. After sign-in the application must recheck seat availability and any pending payment outcome. A five-minute seat hold has a different clock from the session.

```mermaid
sequenceDiagram
    participant B as Browser
    participant A as Worker A
    participant S as Session store
    participant W as Worker B
    B->>A: Sign in at 10.00
    A->>S: Create session
    A-->>B: Session cookie
    B->>W: Choose seat at 10.12
    W->>S: Check and refresh idle time
    B->>A: Logout in another tab
    A->>S: Invalidate session
    B->>W: Open private booking
    W->>S: Check session
    S-->>W: Invalidated
    W-->>B: Sign in again
```

The diagram shows an alternative ending with explicit logout. A worker that caches an accepted session for 30 seconds can keep allowing requests for up to that interval after deletion unless invalidation reaches it earlier. For sensitive actions, check current state and prevent an older worker from restoring a deleted session with a late refresh.

At 20,000 active sessions and 2 KB per record, the raw data takes about 40 MB before replication and indexes. A background refresh every ten seconds could generate 2,000 writes per second if every read resets expiry. Decide which activity counts before optimizing the store.

## Try it yourself · Test both clocks at the boundary

Predict the output, then save this example as `experiment.py` and run `python3 experiment.py` with Python 3.9 or later. It runs offline with the standard library.

```python
def active(start, last_action, now, revoked=False):
    deadline = min(start + 60, last_action + 15)
    return not revoked and now < deadline

print([active(0, 12, t) for t in (26, 27)])
print([active(0, 56, t) for t in (59, 60)])
assert not active(0, 12, 13, revoked=True)
```

<details>
<summary>Expected output and what to change</summary>

```text
[True, False]
[True, False]
```

Times are minutes since sign-in, assuming a valid history of prior activity. Change the idle window to 20. The first pair becomes true twice while the absolute deadline still ends the second session at minute 60.

</details>

**Practice in the [C# lab](../hands-on-labs/csharp/06-redis-caching/README.md).** Identify what happens on a cache miss. For a session store, explain why a missing record must require fresh identity evidence before a private page can be served.

## Trace a library kiosk session

A librarian signs in. The server creates a session record containing the user ID and expiry, then sends a random session identifier in a cookie. On the next request the browser includes the cookie and the server retrieves that record. The session store can hold permissions or link to current policy. Decide which values may be cached and how quickly a role change must take effect.

A shared workstation makes logout concrete. Expire the cookie and invalidate the server record. If another open tab submits a request with the old identifier, the server should require login. A screen already showing a borrowed-book list may still contain private data. Clear the client view and choose appropriate caching rules for private pages.

**Make a prediction.** Would a short idle timeout alone sign out a kiosk that keeps polling every ten seconds?

<details>
<summary>Compare your reasoning</summary>

Only if the idle policy distinguishes meaningful user activity from background requests. Specify what counts as activity and impose an absolute session lifetime.

</details>

## Practice

A worker restarts, then the user logs out from another tab. State the expected results.

<details>
<summary>Worked answer</summary>

A durable shared session allows the next worker to continue after restart. After server-side invalidation, both tabs lose access on their next protected request. A cached page can still display old information.

</details>

## Interview follow-up

What if the session store is unavailable during checkout?

<details>
<summary>Compare your reasoning</summary>

Fail closed for authenticated writes and surface a recoverable service error. Monitor store latency and distinguish that outage from an expired login.

</details>

## Design review

**How should the app handle an unavailable session store?**

<details>
<summary>Worked answer</summary>

Distinguish an infrastructure failure from an invalid session. Keep protected writes closed and return a temporary service error. Avoid discarding all browser sessions during a brief outage.

</details>

**What can go wrong if logout races with an activity update?**

<details>
<summary>Worked answer</summary>

A late unconditional write can recreate deleted state. Refresh only the existing matching session generation and make invalidation final for that generation.

</details>

## What to remember

The effective lifetime is the earliest applicable deadline. Logout, expiry, store outages and seat-hold expiry require different recovery paths.

[Continue to API versioning](18-api-versioning.md)

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
