# Implementation review handoff

The roadmap's 208 written topics are separate from this implementation track: 23 runnable C# labs and four C# capstones. This page records reproducible checks and the limits of their evidence. It has not been submitted to Claude or an outside reviewer.

| Project | Run or test | First thing to check |
| --- | --- | --- |
| [REST API](hands-on-labs/csharp/01-rest-api/README.md) | Run the server then its Python HTTP check; run the deterministic C# checks linked in the guide. [Review-follow-up CI](https://github.com/laggisettysurendrakumar/system-design-zero-to-expert/actions/runs/48902723367) | One process only: simultaneous seats, expired replays and clock steps. |
| [JWT API](hands-on-labs/csharp/02-jwt-auth/README.md) | `bash hands-on-labs/csharp/02-jwt-auth/check-local.sh` | Valid authentication is not permission to read another user's booking. The issuer and keys are local-only. |
| [NGINX load balancing](hands-on-labs/csharp/03-nginx-load-balancing/README.md) | `bash hands-on-labs/csharp/03-nginx-load-balancing/check-local.sh` | Read-only request distribution, passive failover, and localhost-only host exposure. |
| [YARP reverse proxy](hands-on-labs/csharp/04-reverse-proxy/README.md) | `bash hands-on-labs/csharp/04-reverse-proxy/check-local.sh` | Route matching, prefix removal, stripped credentials, and one failed upstream while the other remains reachable. |
| [Distributed rate limiter](hands-on-labs/csharp/05-distributed-rate-limiter/README.md) | `bash hands-on-labs/csharp/05-distributed-rate-limiter/check-local.sh` | Atomic shared admission and fail-closed Redis outage. Synthetic IDs are not production authentication. |

The [Course checks history](https://github.com/laggisettysurendrakumar/system-design-zero-to-expert/actions/workflows/checks.yml) associates each run with a commit. A successful build and test do not imply production certification. For independent review findings already recorded, see the [REST lab review](hands-on-labs/csharp/01-rest-api/REVIEW.md). The [JWT lab review](hands-on-labs/csharp/02-jwt-auth/REVIEW.md) records a separate source inspection. See the [NGINX lab review](hands-on-labs/csharp/03-nginx-load-balancing/REVIEW.md) for the failure-test boundary. The [YARP lab review](hands-on-labs/csharp/04-reverse-proxy/REVIEW.md) records the upstream-error proof. Future labs and capstones are listed in the [implementation roadmap](hands-on-labs/README.md) and [capstone briefs](capstone-projects/README.md).
