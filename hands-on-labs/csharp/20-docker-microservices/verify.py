import json
import os
import sys
import time
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, build_opener

mode = sys.argv[1]
port = int(os.environ["BOOKING_PORT"])
http = build_opener(ProxyHandler({}))

def get(path):
    try:
        with http.open(f"http://127.0.0.1:{port}{path}", timeout=4) as response:
            return response.status, response.read()
    except HTTPError as error:
        with error:
            return error.code, error.read()

assert mode in {"healthy", "unavailable", "recovered"}
expected = 503 if mode == "unavailable" else 200
deadline = time.monotonic() + 25
while True:
    try:
        code, body = get("/quotes/42")
    except (URLError, TimeoutError):
        code, body = 0, b""
    if code == expected:
        break
    if time.monotonic() >= deadline:
        raise AssertionError((mode, code, body))
    time.sleep(0.2)

if expected == 200:
    assert json.loads(body) == {"id": 42, "name": "Weekend train", "priceInr": 750, "currency": "INR"}
    assert get("/quotes/99")[0] == 404
else:
    assert json.loads(body)["title"] == "Catalog unavailable"
assert get("/healthz")[0] == 200
print(f"PASS {mode}: quote status {code}")
