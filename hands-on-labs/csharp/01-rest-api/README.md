# Lab 01: Build a booking REST API in C#

Start a real HTTP server and prove that eight buyers cannot all claim the same seat. You need the .NET 10 SDK and Python 3 for the optional HTTP smoke test. This lab uses fake seats, no login, and no database. Run it on localhost only and do not enter real customer data.

## 1. Start with the customer promise

A seat can have at most one unexpired hold. Repeating a successful request with its original attempt key returns the same hold, even if that hold has since expired. This replay rule is separate from seat ownership: two different keys still compete for the same seat. A request that failed validation or lost the race does not reserve its attempt key in this teaching version.

Read the [HTTP/API lesson](../../../02-networking-and-apis/06-rest-apis.md) first if status codes and resource URLs are unfamiliar.

## 2. Build and run it

From the repository root:

```sh
dotnet build hands-on-labs/csharp/01-rest-api/BookingApi.csproj
dotnet run --no-launch-profile --project hands-on-labs/csharp/01-rest-api/BookingApi.csproj -- --urls http://127.0.0.1:5081
```

Keep that terminal open. In another terminal, try the initial read, create a hold, and repeat exactly the same creation:

```sh
curl -i http://127.0.0.1:5081/seats
curl -i http://127.0.0.1:5081/holds \
  -H 'Content-Type: application/json' -H 'Idempotency-Key: demo-01' \
  --data '{"seatId":"A1"}'
curl -i http://127.0.0.1:5081/holds \
  -H 'Content-Type: application/json' -H 'Idempotency-Key: demo-01' \
  --data '{"seatId":"A1"}'
```

Use `curl.exe` in PowerShell if `curl` resolves to a different command; put the arguments on one line if your shell does not support the shown line continuation. Expect `201 Created` with a `Location` header, then `200 OK` with the same hold ID. Replace the key with a new one and try the same seat again before expiration: expect `409 Conflict`. A missing key is `400`, an unknown seat or hold is `404`.

## 3. Follow the implementation

1. [Program.cs](Program.cs) registers one in-memory store for the application and maps the HTTP routes. Request-body and header binding turn HTTP input into typed arguments. The route validates input and converts store outcomes to status codes.
2. The store keeps separate indexes for holds, attempt keys and the current hold on each seat. It takes a lock while checking and updating them. If the check and write weren't in one critical section, two requests could both see the seat as available.
3. [HoldStore.cs](HoldStore.cs) measures the five-minute lease with a monotonic clock: moving the wall clock backward does not revive an expired hold. The returned UTC expiry is a nominal display timestamp. The store also requires that the hold is still the current owner. Expired results remain addressable for replay; this lab retains attempts for the process lifetime.
4. Connection loss after the server commits its in-memory result is not proof of failure. Send the original key when retrying. A different key requests a different operation.

## 4. Verify under contention

Restart the API to clear the manual exercise, then run [the smoke test](smoke.py):

```sh
python3 hands-on-labs/csharp/01-rest-api/smoke.py
```

It checks HTTP status, the Location header, repeat requests and eight concurrent attempts using distinct keys on one seat. Exactly one returns 201; seven return 409. Stop the server with Ctrl+C.

Run the deterministic [C# domain checks](tests/Program.cs) separately; no HTTP process or five-minute wait is needed:

```sh
dotnet run --project hands-on-labs/csharp/01-rest-api/tests/HoldStoreChecks.csproj
```

They test the exact expiry boundary, reclaiming after expiry, replaying an old key, correcting the wall clock and concurrent attempts using the same key. The unauthenticated lookup route is intentionally for localhost teaching only.

## 5. Design review

The lock protects only **one running process**. Start two instances and they have different maps; both could accept the same seat. Restart either one and its inventory and replay history reset. For a real service, keep the authoritative hold and replay record together in a database transaction, implement authentication and tenant scoping, and test multiple replicas and expired replays. Don't extend this sample to handle real reservations without those changes.

**Practice:** Why not return 201 every time the same key arrives? A 201 on the first call tells the client the hold was created. The replay returns the existing resource and intentionally reports 200. Consistency comes from the returned identity and outcome, not from repeating the original status code.

[Independent review notes](REVIEW.md) · [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/overview)
