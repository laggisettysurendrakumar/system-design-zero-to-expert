import json
from pathlib import Path
import re
import sys
import time
from urllib.request import ProxyHandler, build_opener

root, revision, deleted = sys.argv[1:]
root = Path(root)
slices = json.loads((root / "endpoints.json").read_text())["items"]
ready = {ep["targetRef"]["name"] for sl in slices for ep in sl["endpoints"]
         if ep["conditions"].get("ready", False)}
assert len(ready) == 2 and deleted not in ready, ready

deadline = time.monotonic() + 10
while time.monotonic() < deadline:
    if match := re.search(r"Forwarding from 127\.0\.0\.1:(\d+) ->", (root / "forward.log").read_text()):
        break
    time.sleep(0.1)
else:
    raise AssertionError("port-forward did not start")

http = build_opener(ProxyHandler({}))
with http.open(f"http://127.0.0.1:{match[1]}/quote", timeout=5) as response:
    body = json.load(response)
assert body["pod"] in ready and body["revision"] == revision and body["priceInr"] == 750, body
print(f"PASS {revision}: two ready service endpoints, quote from {body['pod']}")
