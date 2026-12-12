# Dockerize a booking service and its catalog

A Docker image is a recipe already baked into a package. A container is one running copy of the package. Here, two containers run the same C# image in different roles: Booking asks Catalog for a train description and price. Docker Compose joins them to a network so Booking can use the name `catalog`, even when the address assigned to a container changes.

## 1. Build and exercise the application

Install Docker with the Compose v2 plugin, Bash and Python 3. From the repository root:

```bash
bash hands-on-labs/csharp/20-docker-microservices/check-local.sh
```

Expect `PASS healthy: quote status 200`, `PASS unavailable: quote status 503`, then `PASS recovered: quote status 200`. The script creates a uniquely named Compose project and cleans up its containers and network on exit. The built image remains cached.

## 2. Separate the build environment from runtime

The Dockerfile uses the .NET SDK image to restore and publish. Only the published output goes into the smaller ASP.NET runtime stage. Changing `Program.cs` does not invalidate the package restore layer unless the project file changes. `EXPOSE` documents the port; it does not make it reachable from the host by itself.

## 3. Pass role and destination as runtime configuration

Compose starts two containers from the one built image. Catalog serves a fixed synthetic train at `/items/42`; Booking calls it when serving `/quotes/42`. Inside Booking, `localhost` would mean Booking itself. The Compose network resolves `catalog` to the sibling service. Only Booking has a published host port, bound to loopback. Catalog has no host port mapping, but other containers connected to the same network can reach it. The network is not an authentication boundary or a guarantee of no outbound access.

## 4. Test the break and the recovery

The test uses the host to request Booking, verifies the actual catalog response and checks that unknown items remain 404. It stops Catalog and asserts Booking still responds to its own liveness probe while a quote returns 503. Restarting Catalog restores the quote without restarting Booking. Compose startup order is not readiness; the harness waits for the complete request round trip rather than treating a started container as ready. Stopping Catalog is not a test of a slow upstream.

## 5. Inspect a real runtime boundary

The final runtime image runs as a non-root UID. Compose drops Linux capabilities, sets a read-only root filesystem and prevents privilege escalation. The check verifies the running user and read-only root, not a comprehensive security baseline. No service has persistent data.

To inspect manually, from this folder with port 5080 free. Expect the three curls to return 200, 503 and 200 respectively. Unlike the automated check (where Docker picks the port), these commands use the default port:

```bash
docker compose build catalog
docker compose up -d --no-build
curl --noproxy '*' --retry 6 --retry-connrefused --retry-delay 1 -i http://127.0.0.1:5080/quotes/42
docker compose stop catalog
curl --noproxy '*' -i http://127.0.0.1:5080/quotes/42
docker compose start catalog
curl --noproxy '*' --retry 6 --retry-connrefused --retry-delay 1 -i http://127.0.0.1:5080/quotes/42
docker compose down
```

**Practice:** Why is there no `ports` entry for Catalog? Booking reaches it by service name on their shared network, so a host mapping would add access without helping the application. Try replacing `catalog` with `localhost` in the Booking config to see what that namespace difference means; then restore it.

The exercise is single-host and uses mutable .NET image tags, not digest-pinned production releases. In production consider signed/scanned, pinned artifacts, richer health checks, service identity, secret handling, observability and separate service images where release cycles differ. See Docker’s [Compose startup guide](https://docs.docker.com/compose/how-tos/startup-order/) and [multi-stage builds](https://docs.docker.com/build/building/multi-stage/).
