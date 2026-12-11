"""Black-box checks. Use a fresh process; the in-memory store should be empty."""
import concurrent.futures
import json
import sys
import time
import urllib.error
import urllib.request
import uuid

base = sys.argv[1].rstrip("/") if len(sys.argv) > 1 else "http://127.0.0.1:5081"


def request(path, payload=None, key=None):
    data = None if payload is None else json.dumps(payload).encode()
    headers = {} if data is None else {"Content-Type": "application/json"}
    if key is not None:
        headers["Idempotency-Key"] = key
    req = urllib.request.Request(base + path, data=data, headers=headers)
    try:
        response = urllib.request.urlopen(req, timeout=5)
    except urllib.error.HTTPError as err:
        response = err
    with response:
        raw = response.read()
        return response.status, json.loads(raw) if raw and response.headers.get_content_type() == "application/json" else None, response.headers


for _ in range(100):
    try:
        if request("/healthz")[0] == 200:
            break
    except urllib.error.URLError:
        pass
    time.sleep(0.2)
else:
    raise AssertionError("Booking API did not become healthy")

prefix = uuid.uuid4().hex
assert request("/seats")[1] == [
    {"seatId": "A1", "available": True},
    {"seatId": "A2", "available": True},
    {"seatId": "A3", "available": True},
]
assert request("/holds", {"seatId": "A1"})[0] == 400
assert request("/holds", {"seatId": "Z99"}, prefix + "-unknown")[0] == 404
assert request("/holds/" + str(uuid.uuid4()))[0] == 404
first, hold, headers = request("/holds", {"seatId": "a1"}, prefix + "-first")
assert (first, hold["seatId"], hold["status"]) == (201, "A1", "held")
assert headers["Location"] == "/holds/" + hold["id"]
assert request(headers["Location"])[1] == hold
assert request("/holds", {"seatId": "A1"}, prefix + "-first")[:2] == (200, hold)
assert request("/holds", {"seatId": "A2"}, prefix + "-first")[0] == 409
assert request("/holds", {"seatId": "A1"}, prefix + "-another")[0] == 409


def compete(n):
    return request("/holds", {"seatId": "A2"}, f"{prefix}-race-{n}")[0]


with concurrent.futures.ThreadPoolExecutor(max_workers=8) as executor:
    statuses = list(executor.map(compete, range(8)))
assert statuses.count(201) == 1 and statuses.count(409) == 7, statuses
assert [row["available"] for row in request("/seats")[1]] == [False, False, True]
print("REST API smoke checks passed: validation, lookup, replay, conflict, and concurrent seat claims")
