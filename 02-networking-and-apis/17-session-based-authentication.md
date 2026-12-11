# Session-based authentication

[Previous lesson](16-openid-connect.md) · [Module index](README.md)

## What it means

**Session-based authentication** lets a server remember a successful sign-in across requests. It keeps a **session**, a record linking an identifier to a user and an expiry. A browser typically stores the random identifier in a cookie and sends it on subsequent requests. The server looks up the record before treating the caller as signed in.

## Why it matters

Individual HTTP requests do not carry a memory of earlier exchanges. A session provides continuity so the user can move between pages without entering credentials each time. Keeping the record on the server also allows logout to invalidate it, provided every worker consults the same session state.

## Apply the concept

**How can a signed-in browser survive an application restart?**

Rotate the identifier after login and privilege changes. Use HTTPS, Secure, HttpOnly and a suitable SameSite policy. Protect state-changing requests against cross-site request forgery using the application’s framework protections. Apply idle and absolute expiry. On logout invalidate the server record and expire the cookie.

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

[Primary reading](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
