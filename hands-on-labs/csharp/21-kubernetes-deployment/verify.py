import json
from pathlib import Path
import re
import subprocess
import sys
import time
from urllib.request import ProxyHandler, build_opener

mode, revision, deleted, context, namespace, root = sys.argv[1:]
root = Path(root)

def get(resource, selector):
    result = subprocess.run(
        ["kubectl", "--context", context, "-n", namespace, "--request-timeout=4s",
         "get", resource, "-l", selector, "-o", "json"],
        check=True, capture_output=True, text=True, timeout=5,
    )
    return json.loads(result.stdout)["items"]

def expected_pod(pod):
    if pod["metadata"].get("deletionTimestamp"):
        return False
    ready = any(c["type"] == "Ready" and c["status"] == "True"
                for c in pod["status"].get("conditions", []))
    current = any(e["name"] == "COURSE_REVISION" and e.get("value") == revision
                  for c in pod["spec"]["containers"] if c["name"] == "api"
                  for e in c.get("env", []))
    return ready and current

if mode == "endpoints":
    deadline = time.monotonic() + 55
    while time.monotonic() < deadline:
        pods = get("pods", "app=quotes")
        expected = {pod["metadata"]["name"] for pod in pods if expected_pod(pod)}
        slices = get("endpointslices", "kubernetes.io/service-name=quotes")
        ready = {ep["targetRef"]["name"] for sl in slices for ep in sl["endpoints"]
                 if ep["conditions"].get("ready", False)
                 and not ep["conditions"].get("terminating", False)}
        if ready == expected and len(ready) == 2 and deleted not in ready:
            (root / "ready.json").write_text(json.dumps(sorted(ready)))
            break
        time.sleep(0.5)
    else:
        raise AssertionError("ready pods and Service EndpointSlices did not converge")
    sys.exit(0)

assert mode == "http"
ready = set(json.loads((root / "ready.json").read_text()))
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
