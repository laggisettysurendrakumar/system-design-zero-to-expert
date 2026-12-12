# Independent technical review of Lab 05

A separate AI reviewer inspected staged commit `542d0d9ee05a882aa4b3bc358fbc5bfaddd25293` without independently executing the lab. The script's shared counter and TTL were judged consistent with the documented fixed window.

- The Redis factory is now resolved inside the route's Redis exception boundary. Configuration is parsed at application startup, so a configuration error is not confused with a policy denial.
- The guide distinguishes the tested outage after normal use from a cold deployment or Redis failover. Both warmed APIs are expected to return 503 when Redis stops.
- The manual exercise sends all eight requests in a loop to make the twelve-second boundary observable.
