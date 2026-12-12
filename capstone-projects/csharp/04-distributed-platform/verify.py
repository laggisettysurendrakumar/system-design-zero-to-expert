import json
import os
import re
import sys
import time
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, Request, build_opener

mode, origin, *extra = sys.argv[1:]
assert re.fullmatch(r"http://127\.0\.0\.1:[0-9]+", origin)
if mode == "trace":
    gateway, orders = [Path(p).read_text() for p in extra]
    client_traces = set(re.findall(r"COURSE_GATEWAY Client ([0-9a-f]{32})", gateway))
    consumer_traces = set(re.findall(r"COURSE_TRACE orders Reserved ([0-9a-f]{32})", orders))
    assert client_traces & consumer_traces, "Expected shared gateway and Orders consumer trace"
    print("PASS cross-service trace correlation")
    sys.exit(0)

reader = os.environ["EXPERT_READ_TOKEN"]
writer = os.environ["EXPERT_WRITE_TOKEN"]
http = build_opener(ProxyHandler({}))

def request(path, token=None, body=None):
    headers = {}
    if token is not None:
        headers["Authorization"] = "Bearer " + token
    data = None if body is None else json.dumps(body).encode()
    if data is not None:
        headers["Content-Type"] = "application/json"
    try:
        reply = http.open(Request(origin + path, data, headers), timeout=4)
    except HTTPError as error:
        reply = error
    with reply:
        raw = reply.read()
        return reply.code, json.loads(raw) if raw else {}

def wait_for(f):
    deadline = time.monotonic() + 40
    while time.monotonic() < deadline:
        try:
            if f():
                return
        except (URLError, TimeoutError, ConnectionError):
            pass
        time.sleep(0.2)
    raise AssertionError("Expected gateway state never arrived")

def place(id, quantity, token=writer):
    return request("/api/orders/" + id, token, {"quantity": quantity, "decline": False})[0]

def confirmed(id):
    wait_for(lambda: request("/api/orders/" + id, reader)[1].get("status") == "CONFIRMED")

catalog = "/api/catalog/train"
wait_for(lambda: request("/healthz")[0] == 200)
if mode == "source":
    assert request(catalog)[0] == 401
    assert place("unauthorized", 1, reader) == 403
    # Deployment ready does not prove the Service dataplane is routing yet.
    wait_for(lambda: request("/api/orders/readiness-probe-absent", reader)[0] == 404)
    wait_for(lambda: request(catalog, reader)[0] == 200)
    assert place("durable-1", 2) == 202
    confirmed("durable-1")
    assert request(catalog, reader)[1]["name"] == "Weekend train"
    print("PASS gateway authorization and end-to-end approved order")
elif mode == "outage":
    wait_for(lambda: request(catalog, reader)[0] == 503)
    assert request("/api/orders/durable-1", reader)[0] == 200
    print("PASS dependency failure isolated to catalog")
elif mode == "available":
    wait_for(lambda: request(catalog, reader)[0] == 200)
    print("PASS catalog recovered")
elif mode == "witness":
    confirmed("durable-1")
    assert place("after-cutoff", 1) == 202
    confirmed("after-cutoff")
elif mode == "source-witness":
    confirmed("after-cutoff")
elif mode == "restored":
    confirmed("durable-1")
    assert request("/api/orders/after-cutoff", reader)[0] == 404
else:
    raise AssertionError(mode)
