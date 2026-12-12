import json
from pathlib import Path
import re
import sys
import time
from urllib.error import HTTPError
from urllib.request import ProxyHandler, build_opener

work = Path(sys.argv[1])
app_log = work / "app.log"
http = build_opener(ProxyHandler({}))

def wait_for(observe):
    deadline = time.monotonic() + 12
    while time.monotonic() < deadline:
        if result := observe():
            return result
        time.sleep(0.1)
    raise AssertionError("Timed out awaiting the app or a flag change")

origin = wait_for(lambda: re.search(r"^LAB_URL (http://127\.0\.0\.1:[0-9]+)$",
                                  app_log.read_text(), re.MULTILINE))[1]

def quote(profile):
    with http.open(f"{origin}/quote/{profile}", timeout=3) as response:
        assert response.headers.get("Cache-Control") == "no-store"
        document = json.load(response)
    assert (document["price"], document["currency"]) == (750, "INR")
    if document["layout"] == "preview":
        assert document["display"] == "INR 750.00"
    else:
        assert document["layout"] == "standard" and document["display"] is None
    return document["layout"]

original = json.loads((work / "flags.json").read_text())
def replace(config):
    temp = work / "flags.next"
    temp.write_text(json.dumps(config), encoding="utf-8")
    temp.replace(work / "flags.json")

assert [quote(p) for p in ("pilot", "paused", "regular")] == ["preview", "standard", "standard"]
try:
    http.open(f"{origin}/quote/unknown", timeout=3).close()
except HTTPError as error:
    with error:
        assert error.code == 404
else:
    raise AssertionError("Unknown profile must return 404")
print("PASS cohort targeting, exclusion and unchanged price")
replace({"feature_management": {"feature_flags": [{"id": "FarePreview", "enabled": False}]}})
wait_for(lambda: quote("pilot") == "standard")
assert all(quote(p) == "standard" for p in ("paused", "regular"))
print("PASS live kill switch")
replace(original)
wait_for(lambda: quote("pilot") == "preview")
assert quote("paused") == quote("regular") == "standard"
print("PASS live restoration")
