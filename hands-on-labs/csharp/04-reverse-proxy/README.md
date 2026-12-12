# Lab 04: Route requests with an ASP.NET Core reverse proxy

Run one YARP proxy and two intentionally small upstream web apps from the same C# project. A reverse proxy acts on behalf of the **server**, not the caller: it receives a request on a public-facing route and passes it to a chosen internal service. In this exercise all three processes bind to localhost and all data is synthetic. See the [reverse-proxy lesson](../../../03-traffic-and-delivery/07-reverse-proxy.md) first if you are new to proxies.

## 1. Run the complete demonstration

Install the .NET 10 SDK. To run the automated exercise also install Bash and Python 3. From the repo root:

```sh
bash hands-on-labs/csharp/04-reverse-proxy/check-local.sh
```

The script builds once, starts three real HTTP processes, runs [the assertions](smoke.py), stops inventory, repeats relevant checks and cleans up. It needs ports 5084–5086; stop any older copy of this lab before starting the test.

## 2. Run manually

Build once with `dotnet build` from the lab directory. Then, in three terminals in that same directory, start one process in each:

```sh
dotnet run --no-build --no-launch-profile -- catalog
dotnet run --no-build --no-launch-profile -- inventory
dotnet run --no-build --no-launch-profile -- proxy
```

Start them in order, waiting for each to listen. Then in a fourth terminal:

```sh
curl -i 'http://localhost:5084/catalog/items?item=evt-10'
curl -i 'http://localhost:5084/inventory/availability'
curl -i 'http://localhost:5084/catalog/items?item=unknown'
```

The port 5084 proxy sends the first request to catalog on 5085 and the second to inventory on 5086. The last returns the catalog's 404. Stop inventory with Ctrl+C, repeat the inventory request and observe a proxy error while the catalog request still succeeds.

## 3. Follow a request

1. [Program.cs](Program.cs) starts the chosen mode and restricts each app to loopback. Only proxy mode loads routing.
2. [appsettings.json](appsettings.json) matches the exact allowed GET paths, selects a **cluster** (an upstream group), strips the public prefix, and forwards the query string.
3. Catalog receives `/items?item=evt-10`; its typed handler returns the fixture. YARP returns the upstream status and JSON through the original public response.
4. These fixture routes need no credentials. The config drops incoming Authorization and Cookie headers rather than sending them to a public-data backend. An actual protected API needs reviewed identity propagation and upstream authorization.
5. One cluster being down does not imply the proxy is down: a proxy health check only measures proxy readiness. End-to-end checks exercise each route. The activity timeout bounds inactivity, not a whole request's end-to-end budget.

## 4. Explain the boundary

Lab 03 balances the same kind of work across instances; this lab routes **different work** to different services by path. Do not introduce arbitrary destinations derived from request input. This tiny demo does not terminate production TLS, authorize customers, balance a cluster of replicas or wire a production deadline. Inventory numbers are a non-authoritative read, never confirmation that the seat was claimed.

**Practice:** How could a gateway return the catalog while inventory is down? Keep independent budgets and return a truthful partial response in a route intentionally designed for aggregation. Do not guess or replace current availability with a reservation confirmation.

[Microsoft YARP routing configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/yarp/config-files)
