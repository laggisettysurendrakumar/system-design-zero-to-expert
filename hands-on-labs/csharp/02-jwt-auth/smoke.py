"""Check local ASP.NET authorization using throwaway tokens supplied in the environment."""
import json
import os
import time
import urllib.error
import urllib.request

BASE = "http://localhost:5082"


def request(path, token=None):
    headers = {"Authorization": "Bearer " + token} if token else {}
    req = urllib.request.Request(BASE + path, headers=headers)
    try:
        response = urllib.request.urlopen(req, timeout=4)
    except urllib.error.HTTPError as err:
        response = err
    with response:
        raw = response.read()
        body = json.loads(raw) if raw and response.headers.get_content_type() == "application/json" else None
        return response.status, body


for _ in range(100):
    try:
        if request("/healthz")[0] == 200:
            break
    except urllib.error.URLError:
        pass
    time.sleep(0.2)
else:
    raise AssertionError("JWT Booking API did not become healthy")

alice = os.environ["LAB_JWT_ALICE"]
bob = os.environ["LAB_JWT_BOB"]
unscoped = os.environ["LAB_JWT_UNSCOPED"]
assert request("/bookings/alice-demo")[0] == 401
assert request("/bookings/alice-demo", os.environ["LAB_JWT_WRONG_AUDIENCE"])[0] == 401
assert request("/bookings/alice-demo", os.environ["LAB_JWT_EXPIRED"])[0] == 401
assert request("/bookings/alice-demo", unscoped)[0] == 403
assert request("/bookings/alice-demo", alice) == (200, {"id": "alice-demo", "seat": "A1"})
assert request("/bookings/bob-demo", bob) == (200, {"id": "bob-demo", "seat": "B2"})
assert request("/bookings/alice-demo", bob)[0] == 404
assert request("/bookings/unknown", bob)[0] == 404
print("JWT Lab: missing/expired/wrong audience, missing scope, authorized, cross-account and unknown-resource cases passed")
