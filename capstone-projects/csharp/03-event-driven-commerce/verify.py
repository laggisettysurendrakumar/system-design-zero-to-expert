import json
import re
import sys
import time
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, Request, build_opener

mode, a, b, *extra = sys.argv[1:]
assert re.fullmatch(r"127\.0\.0\.1:[0-9]+", a) and re.fullmatch(r"127\.0\.0\.1:[0-9]+", b)
http = build_opener(ProxyHandler({}))

def get(host, path, body=None):
    data = None if body is None else json.dumps(body).encode()
    request = Request(f"http://{host}{path}", data, {"Content-Type": "application/json"})
    try:
        response = http.open(request, timeout=3)
    except HTTPError as error:
        response = error
    with response:
        raw = response.read()
        return response.status, json.loads(raw) if raw else {}

def wait_for(action):
    deadline = time.monotonic() + 35
    while time.monotonic() < deadline:
        try:
            if action():
                return
        except (URLError, TimeoutError, ConnectionError):
            pass
        time.sleep(0.15)
    raise AssertionError("Service or expected state did not appear")

def order(id, quantity, decline):
    return get(a, "/orders/" + id, {"quantity": quantity, "decline": decline})[0]

if mode == "before":
    for host in (a, b):
        wait_for(lambda: get(host, "/healthz")[0] == 200)
    assert get(b, "/lab/stock")[1]["available"] == 10
    assert get(b, "/catalog/train")[1] == {"name": "Weekend train", "cache": "miss"}
    assert get(b, "/catalog/train")[1] == {"name": "Weekend train", "cache": "hit"}
    assert order("invalid", 0, False) == 400
    assert order("reject-1", 2, True) == 202
    assert order("reject-1", 2, True) == 202
    assert order("reject-1", 3, True) == 409
elif mode == "after":
    wait_for(lambda: get(a, "/orders/reject-1")[1].get("status") == "CANCELLED")
    wait_for(lambda: get(b, "/lab/stock")[1].get("available") == 10)
    assert order("approve-1", 1, False) == 202
    wait_for(lambda: get(a, "/orders/approve-1")[1].get("status") == "CONFIRMED")
    assert get(b, "/lab/stock")[1]["available"] == 9
    print("PASS rejected order restored its two seats; successful order consumed one")
elif mode == "trace":
    log = Path(extra[0]).read_text()
    assert log.count("APPLIED Release reject-1") == 1
    assert "REPLAY Release reject-1 redelivered=True" in log
    spans = {name: (trace, parent) for name, trace, parent in re.findall(
        r"COURSE_TRACE \w+ (Reserve|Reserved|Pay|Declined|Release|Released) ([0-9a-f]{32}) ([0-9a-f]{16})", log)}
    # Follow a payment decline across payment -> orders -> inventory -> orders; success uses different event names.
    assert len({spans[name][0] for name in ("Declined", "Release", "Released")}) == 1
    assert all(spans[name][1] != "0"*16 for name in ("Declined", "Release", "Released"))
    print("PASS real RabbitMQ redelivery, one compensation, and a shared exported trace")
else:
    raise AssertionError(mode)
