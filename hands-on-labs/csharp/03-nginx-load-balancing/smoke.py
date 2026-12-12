"""Exercise the real NGINX listener and distinguish its ASP.NET backends."""
import argparse
import json
import time
import urllib.error
import urllib.request

BASE = "http://127.0.0.1:5083"


def observe():
    with urllib.request.urlopen(BASE + "/backend", timeout=4) as response:
        result = json.load(response)
    assert result["route"] == "catalog", result
    return result["backend"]


def assert_http_error(path, method, expected):
    try:
        urllib.request.urlopen(urllib.request.Request(BASE + path, method=method), timeout=4)
    except urllib.error.HTTPError as err:
        assert err.code == expected, err.code
    else:
        raise AssertionError(f"Expected HTTP {expected} for {method} {path}")


parser = argparse.ArgumentParser()
parser.add_argument("mode", choices=["both", "only-a"])
expected = {"a", "b"} if parser.parse_args().mode == "both" else {"a"}
for _ in range(30):
    try:
        seen = {observe() for _ in range(12)}
        if seen == expected:
            break
    except (urllib.error.URLError, TimeoutError):
        seen = set()
    time.sleep(0.5)
else:
    raise AssertionError(f"Expected {expected}, observed {seen}")

assert_http_error("/private", "GET", 404)
assert_http_error("/backend", "POST", 403)
print(f"NGINX returned instances {sorted(seen)}; unknown route and POST were blocked")
