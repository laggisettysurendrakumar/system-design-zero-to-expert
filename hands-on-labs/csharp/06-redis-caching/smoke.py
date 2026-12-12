"""Test a real Redis cache-aside stack through the HTTP entry point."""
import json
import sys
import time
import urllib.error
import urllib.request

BASE = "http://127.0.0.1:5089"


def get(path):
    try:
        response = urllib.request.urlopen(BASE + path, timeout=5)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        return response.status, json.load(response)


if sys.argv[1] == "invalid":
    code, result = get("/catalog/evt-11")
    assert (code, result["servedFrom"], result["item"]["title"]) == (200, "source", "Example matinee")
    assert get("/catalog/evt-11")[1]["servedFrom"] == "cache"
    print("Incomplete cached JSON reloaded from origin and replaced.")
    raise SystemExit(0)

if sys.argv[1] == "down":
    assert get("/healthz")[0] == 200
    code, result = get("/catalog/evt-11")
    assert (code, result["servedFrom"], result["item"]["id"]) == (200, "source-fallback", "evt-11")
    print("Redis is unavailable; bounded synthetic origin fallback served the event.")
    raise SystemExit(0)

for _ in range(60):
    try:
        if get("/healthz")[0] == 200:
            break
    except (urllib.error.URLError, OSError):
        pass
    time.sleep(0.25)
else:
    raise AssertionError("API did not become live")

first = get("/catalog/evt-10")
second = get("/catalog/evt-10")
assert (first[0], first[1]["servedFrom"], first[1]["sourceReads"]) == (200, "source", 1), first
assert (second[0], second[1]["servedFrom"], second[1]["sourceReads"]) == (200, "cache", 1), second
assert first[1]["item"] == second[1]["item"]
assert get("/catalog/unknown")[0] == 404
assert get("/catalog/unknown")[0] == 404
assert get("/diagnostics")[1]["sourceReads"] == 3, "the missing item was not stored"
time.sleep(5.2)
expired = get("/catalog/evt-10")
assert (expired[0], expired[1]["servedFrom"], expired[1]["sourceReads"]) == (200, "source", 4), expired
print("Redis cache-aside verified: miss, hit, 404 policy and expiry.")
