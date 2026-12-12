"""Black-box shared admission, timeout-window and outage checks."""
import concurrent.futures
import json
import sys
import time
import urllib.error
import urllib.request
import uuid


def call(port, path, method="GET"):
    req = urllib.request.Request(f"http://127.0.0.1:{port}{path}", method=method)
    try:
        response = urllib.request.urlopen(req, timeout=5)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        raw = response.read()
        body = json.loads(raw) if raw and response.headers.get_content_type() == "application/json" else None
        return response.status, body, response.headers


def admit(port, client):
    return call(port, f"/admissions/{client}", "POST")


ports = [5087, 5088]
if sys.argv[1] == "down":
    for port in ports:
        assert call(port, "/healthz")[0] == 200, "API itself should still be live"
        assert admit(port, "down-" + uuid.uuid4().hex)[0] == 503
    print("Both API instances returned 503 after Redis stopped, not 200 or 429.")
    raise SystemExit(0)

for _ in range(60):
    try:
        status = [call(port, "/healthz") for port in ports]
        if all(result[0] == 200 and result[1] for result in status):
            assert [result[1]["backend"] for result in status] == ["a", "b"]
            if all(admit(port, "warm-" + uuid.uuid4().hex)[0] == 200 for port in ports):
                break
    except (urllib.error.URLError, OSError):
        pass
    time.sleep(0.25)
else:
    raise AssertionError("Both API instances did not become live")

client = "shared-" + uuid.uuid4().hex
with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:
    decisions = list(pool.map(lambda i: admit(ports[i % 2], client), range(10)))

statuses = [result[0] for result in decisions]
assert statuses.count(200) == 4 and statuses.count(429) == 6, statuses
assert {r[1]["backend"] for r in decisions} == {"a", "b"}
assert sorted(r[1]["remaining"] for r in decisions if r[0] == 200) == [0, 1, 2, 3]
limited = next(r for r in decisions if r[0] == 429)
delay = int(limited[2]["Retry-After"])
assert 1 <= delay <= 12, delay
assert admit(5088, "other-" + uuid.uuid4().hex)[0] == 200
assert admit(5087, "not_valid")[0] == 400
time.sleep(delay + 0.25)
renewed = admit(5088, client)
assert renewed[0] == 200 and renewed[1]["remaining"] == 3, renewed[:2]
print("Shared cap: four accepted across both APIs; separate caller and expiry checks passed.")
