import json
from pathlib import Path
import sys
import time
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, build_opener

mode, directory = sys.argv[1:]
directory = Path(directory)
http = build_opener(ProxyHandler({}))
zero = "0" * 16

def request(port, path):
    try:
        with http.open(f"http://127.0.0.1:{port}{path}", timeout=3) as response:
            return response.status, response.read()
    except HTTPError as error:
        with error:
            return error.code, error.read()

def wait_for(predicate):
    deadline = time.monotonic() + 12
    while time.monotonic() < deadline:
        try:
            if result := predicate():
                return result
        except (URLError, TimeoutError):
            pass
        time.sleep(0.1)
    raise AssertionError("Timed out waiting for expected service or exported spans")

def read(service):
    log = (directory / f"{service}.log").read_text(encoding="utf-8")
    # The last line can still be being written while the server runs.
    return [json.loads(line[5:]) for line in log.splitlines(keepends=True)
            if line.startswith("SPAN ") and line.endswith("\n")]

def by_kind(spans, service, kind):
    return [span for span in spans if span["kind"] == kind and span["service"] == service]

def check(trace, success):
    spans = [span for service in ("front", "inventory") for span in read(service)
             if span["trace"] == trace]
    expected = 4 if success else 3
    if len(spans) < expected:
        return False
    assert len(spans) == len({span["id"] for span in spans}) == expected, spans
    assert all(span["duration_ms"] >= 0 for span in spans), spans
    (root,) = by_kind(spans, "front", "Server")
    (internal,) = by_kind(spans, "front", "Internal")
    (client,) = by_kind(spans, "front", "Client")
    assert root["parent"] == zero and internal["parent"] == root["id"], spans
    assert internal["name"] == "preview.check-stock" and client["parent"] == internal["id"], spans
    if success:
        (downstream,) = by_kind(spans, "inventory", "Server")
        assert downstream["parent"] == client["id"], spans
        assert all(span["status"] != "Error" for span in spans), spans
    else:
        assert internal["status"] == "Error", spans
    return trace

def fresh_trace():
    return [span["trace"] for span in by_kind(read("front"), "front", "Server")
            if span["trace"] not in before] or None

if mode == "healthy":
    for port in (5090, 5091):
        wait_for(lambda: request(port, "/health")[0] == 200)
elif mode != "unavailable":
    raise SystemExit("expected healthy or unavailable")

before = {span["trace"] for span in read("front")}
status, body = request(5090, "/bookings/preview")
success = mode == "healthy"
assert (status, json.loads(body).get("available")) == ((200, True) if success else (503, None))
(trace,) = wait_for(fresh_trace)
wait_for(lambda: check(trace, success))
print(f"PASS {mode}: exporter reconstructed trace {trace}")
