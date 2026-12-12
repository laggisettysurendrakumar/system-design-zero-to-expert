# Independent technical review of Lab 02

A separate AI reviewer inspected staged commit `52f26fbbc68b00410d21e4bf376bd6216a7c88d1` and did not find a blocking source issue. This was not an independent execution or external certification. [The staged GitHub checks](https://github.com/laggisettysurendrakumar/system-design-zero-to-expert/actions/runs/48903439919) passed.

The review requested stronger token-validation regression coverage and clearer manual startup steps. [The smoke checks](smoke.py) now include SDK-issued synthetic tokens with the wrong audience and an expired lifetime, in addition to missing tokens, insufficient scope and resource ownership. Issuer enforcement is configured in source; a distinct wrong-issuer regression case is not included in this local harness. [The guide](README.md) now puts token issuance, server startup and the HTTP request in copyable chronological steps.

The identity setup is intentionally local-only. An external identity provider, real booking data, TLS configuration, deployment authorization and key lifecycle testing remain outside this lab.
