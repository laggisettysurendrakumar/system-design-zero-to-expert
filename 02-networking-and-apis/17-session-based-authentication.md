# Session-based authentication

[Previous lesson](16-openid-connect.md) · [Module index](README.md)

**Design question** · How can a signed-in browser survive an application restart?

A server-side session stores login state behind a random opaque identifier in a browser cookie. Each request presents the cookie and the server retrieves the associated record. Shared storage allows another worker to handle the next request. The lookup adds a dependency to authenticated traffic.

## Follow the request

Rotate the identifier after login and privilege changes. Use HTTPS, Secure, HttpOnly and a suitable SameSite policy. Protect state-changing requests against cross-site request forgery using the application’s framework protections. Apply idle and absolute expiry. On logout invalidate the server record and expire the cookie.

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
