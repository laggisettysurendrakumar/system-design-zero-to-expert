# Test a local C# API with k6

One request can succeed even when a service struggles under concurrent traffic. A load-test script runs repeated, measured requests. A threshold is a pass/fail line for the whole experiment, not just one request. In this lesson k6 makes a small number of synthetic reads against the ASP.NET Core service included in this folder.

## 1. Run the experiment

Install Docker and Bash. From the repository root:

```bash
bash hands-on-labs/csharp/23-k6-load-testing/check-local.sh
```

Expect the normal run to meet the thresholds. The second run should show failed thresholds for the deliberately broken endpoint. The wrapper checks the expected native k6 exit code, then prints `PASS baseline met thresholds; fault run returned synthetic HTTP 503 and failed thresholds`. A missing image, unobserved synthetic 503, or unrelated runner error is not a pass. The wrapper does not identify which combination of thresholds failed.

## 2. Know which traffic is in scope

The script creates its own internal Docker network and starts the sample API and k6 on it. Neither publishes a host port. The k6 script has only one fixed destination, `quote-api:8080`, and one of two hard-coded paths. The network and app are created by the harness. There is no setting for a remote website or external target.

## 3. Understand the baseline and the fault

[Program.cs](Program.cs) serves a fixed INR 750 quote and a separate, intentional 503 route. [quotes.js](quotes.js) makes each request with a one-second timeout, verifies status and price, and sleeps 200 milliseconds between iterations. Two virtual users run for five seconds, followed by a brief grace period. With a fixed number of users, a slower server naturally produces fewer iterations. It is not a fixed request rate.

## 4. Read both outcomes

- `http_reqs`: require at least ten requests so an empty run can't pass.
- `http_req_failed`: less than 1% HTTP failure, as measured by k6.
- `http_req_duration`: p95 below one second. The p95 describes the 95th percentile across recorded request durations; it is not the maximum. It excludes connection setup and time blocked before sending.
- `checks`: require all status and response-body checks to pass. A 200 with the wrong fare should fail this condition.

A fast 503 can pass the latency threshold and still fail the experiment. The second run demonstrates exactly why correctness and latency belong together. A failed threshold produces a non-zero exit from k6, which CI can treat as a failure. Here the wrapper expects that failure only for the deliberate fault.

**Practice:** Change the C# baseline fare from 750 to 751 while leaving the expected value alone. Rerun the harness. Expect the response-body threshold to fail even though the API returns 200. Restore the fare afterward.

## Don't overread this result

A five-second, two-user smoke test on one runner isn't a throughput benchmark or capacity forecast. The fixed thresholds teach the mechanism. Production capacity work needs representative traffic, a separately approved target, a reasoned duration, measurement of generator limits and system telemetry. This lab has no dependency load, writes, ramp-up or soak test. See Grafana's guides to [k6 thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/) and [constant virtual users](https://grafana.com/docs/k6/latest/using-k6/scenarios/executors/constant-vus/).
