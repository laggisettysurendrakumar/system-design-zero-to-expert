"""Probe the actual proxy processes and compare route and failure outcomes."""
import json
import time
import sys
import urllib.request
import urllib.error

BASE = "http://localhost:5084"


def request(path, method="GET", headers=None):
    req = urllib.request.Request(BASE + path, method=method, headers=headers or {})
    try:
        response = urllib.request.urlopen(req, timeout=5)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        raw = response.read()
        value = json.loads(raw) if raw and response.headers.get_content_type() == "application/json" else None
        return response.status, value


if sys.argv[1] == "routes":
    for _ in range(60):
        try:
            if request("/catalog/items?item=evt-10")[0] == 200 and request("/inventory/availability")[0] == 200:
                break
        except (urllib.error.URLError, TimeoutError):
            pass
        time.sleep(0.25)
    else:
        raise AssertionError("Upstream processes did not become reachable")

catalog = request("/catalog/items?item=evt-10", headers={"Authorization": "Bearer lab-only", "Cookie": "fixture=demo"})
assert catalog == (200, {"service": "catalog", "item": "evt-10", "name": "Example concert", "receivedCredentials": False}), catalog
assert request("/catalog/items?item=missing") == (404, {"service": "catalog", "error": "Unknown item."})
assert request("/items")[0] == 404
assert request("/catalog/items", "POST")[0] == 405
inventory = request("/inventory/availability")
if sys.argv[1] == "routes":
    assert inventory == (200, {"service": "inventory", "item": "evt-10", "availableSeats": 3, "authoritative": False}), inventory
else:
    assert inventory[0] in (502, 503), inventory
print(f"Reverse proxy checked: {sys.argv[1]}")
