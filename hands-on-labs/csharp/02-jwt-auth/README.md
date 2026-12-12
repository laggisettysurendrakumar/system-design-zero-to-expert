# Lab 02: Protect an ASP.NET Core booking endpoint with JWTs

Build a runnable booking API that can answer two separate questions: “Can I trust this caller's token?” and “May this caller read this booking?” The service runs only on localhost and only in Development. Use synthetic accounts, not real credentials. The [authentication and authorization lesson](../../../02-networking-and-apis/13-authentication-and-authorization.md) explains the difference.

## 1. What you need

Install .NET 10. Python 3 and Bash are only needed for the automated workflow below. On Windows, run the test script in WSL or Git Bash with a compatible .NET installation, or follow the manual PowerShell exercise.

## 2. Run the test as a single command

From the repository root:

```sh
bash hands-on-labs/csharp/02-jwt-auth/check-local.sh
```

The script creates three short-lived development-only tokens with the official SDK, starts the built web app, runs [the HTTP checks](smoke.py) and stops the app. Expected outcomes: 401 without a token, 403 with a valid token lacking scope, 200 for the owner, and 404 for a different owner's booking or an unknown booking. These are authorization contract tests, not a security certification.

## 3. Run the app and make a manual request

Open two terminals in `hands-on-labs/csharp/02-jwt-auth`. In the first, create a synthetic token before starting the app. Set `ASPNETCORE_ENVIRONMENT=Development` and start the app in the second terminal after token creation:

```sh
ALICE=$(dotnet user-jwts create --name alice --audience booking-lab-local --claim lab_account=alice --scope bookings.read --valid-for 10m --output token)
curl -i -H "Authorization: Bearer $ALICE" http://localhost:5082/bookings/alice-demo
```

```sh
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile
```

Use the curl example after the listening URL is shown. In PowerShell, replace the first line with `$ALICE = dotnet user-jwts create --name alice --audience booking-lab-local --claim lab_account=alice --scope bookings.read --valid-for 10m --output token`, use `curl.exe`, and set the server environment with `$env:ASPNETCORE_ENVIRONMENT = "Development"` before the dotnet command. Keep tokens in the shell only; don't paste them into chat, logs or commits.

## 4. Follow the code

1. [Program.cs](Program.cs) uses Microsoft's JWT bearer handler to check signatures, issuer, audience and lifetime. It reads the app's local signing keys from the development SDK setup, not a hard-coded secret.
2. The read policy requires a supported synthetic account and the `bookings.read` scope. The token can be valid while the route is still forbidden.
3. The handler then checks booking ownership. Scope alone does not authorize every booking. This API returns the same 404 for another user's booking and an unknown booking, so the response doesn't reveal existence. It returns only the booking ID and seat.
4. The official token tool keeps signing material in the local user-secrets store, and may update the ignored development settings file. It does not make this a real identity provider.

## 5. Reason about production

A JWT is a signed set of claims, not automatically encrypted. Don't put private booking details inside it. Real services should trust a configured identity provider over TLS and use its published signing keys, rotation, issuer/audience configuration, scoped access tokens, and lifecycle policies. This demonstration uses HTTP only on the loopback listener, refuses to run outside Development, and deliberately has no public token issuer or real account database.

**Practice:** Why can't a valid token for Bob read Alice's booking? A signature establishes trusted claims within the lab, and a scope grants a type of operation, but neither establishes ownership of every resource. The route must check the requested booking against the caller's account.

[Official SDK development tokens](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0)
