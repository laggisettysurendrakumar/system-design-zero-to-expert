from concurrent.futures import ThreadPoolExecutor
from contextlib import closing, contextmanager
import json
from pathlib import Path
import re
import sqlite3
import subprocess
import sys
from tempfile import TemporaryDirectory
import time
from urllib.error import HTTPError
from urllib.request import HTTPRedirectHandler, ProxyHandler, Request, build_opener

class DontFollow(HTTPRedirectHandler):
    def redirect_request(self, *args, **kwargs):
        return None

dll = Path(sys.argv[1]).resolve()

@contextmanager
def server(db, log):
    with log.open("wb") as stdout:
        process = subprocess.Popen(["dotnet", str(dll), str(db)], stdout=stdout, stderr=subprocess.STDOUT)
        try:
            deadline = time.monotonic() + 12
            while time.monotonic() < deadline:
                if process.poll() is not None:
                    raise AssertionError("server exited during startup")
                if match := re.search(r"^LAB_URL (http://127\.0\.0\.1:[0-9]+)$", log.read_text(), re.MULTILINE):
                    break
                time.sleep(0.1)
            else:
                raise AssertionError("server did not start")
            yield match[1]
        except Exception:
            print(log.read_text(), file=sys.stderr)
            raise
        finally:
            if process.poll() is None:
                process.terminate()
                try:
                    process.wait(timeout=8)
                except subprocess.TimeoutExpired:
                    process.kill()
                    process.wait()
                    raise AssertionError("server did not stop gracefully")

def request(origin, path, body=None):
    http = build_opener(ProxyHandler({}), DontFollow())
    data = None if body is None else json.dumps(body).encode()
    try:
        reply = http.open(Request(origin + path, data, {"Content-Type": "application/json"}), timeout=5)
    except HTTPError as error:
        reply = error
    with reply:
        assert reply.headers.get("Cache-Control") == "no-store"
        return reply.code, reply.headers, reply.read()

def create(origin, destination):
    code, headers, body = request(origin, "/links", {"destination": destination})
    assert code == 201, (code, body)
    doc = json.loads(body)
    assert re.fullmatch(r"[0-9A-Za-z_-]{12}", doc["code"])
    assert headers["Location"] == doc["path"] == "/r/" + doc["code"]
    return doc["path"]

with TemporaryDirectory() as work:
    db = Path(work) / "links.db"
    log = Path(work) / "app.log"
    destination = "https://example.com/trains/42?day=saturday"
    with server(db, log) as origin:
        for bad in ("javascript:alert(1)", "/relative", "https://user:pass@example.com/", "https://example.com/" + "x"*2048):
            code, _, body = request(origin, "/links", {"destination": bad})
            assert code == 400, (bad[:50], code, body)
        # A separate process-owned connection holds the database writer slot.
        with closing(sqlite3.connect(db, timeout=1)) as locker:
            locker.execute("BEGIN IMMEDIATE")
            code, headers, body = request(origin, "/links", {"destination": destination})
            assert code == 503 and headers["Retry-After"] == "1", (code, body)
            locker.rollback()
        with ThreadPoolExecutor(max_workers=4) as pool:
            paths = list(pool.map(lambda _: create(origin, destination), range(4)))
        assert len(set(paths)) == 4
        assert request(origin, "/r/bad!")[0] == 404
        missing = next("/r/" + (str(i) * 12) for i in range(10) if "/r/" + (str(i) * 12) not in paths)
        assert request(origin, missing)[0] == 404

    # A read-only connection independently confirms four durable rows after the first process stops.
    with closing(sqlite3.connect(db.as_uri() + "?mode=ro", uri=True)) as sqlite:
        assert sqlite.execute("SELECT count(DISTINCT code) FROM links").fetchone() == (4,)

    with server(db, log) as origin:
        for path in paths:
            code, headers, _ = request(origin, path)
            assert code == 302 and headers["Location"] == destination
    print("PASS invalid input, temporary writer lock, concurrent inserts and durable redirects after API restart")
