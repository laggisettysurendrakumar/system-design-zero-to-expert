# Capstone 1: Build a durable URL shortener

A short link is a lookup key, like a parcel pickup code. The server records the long address once and later looks it up by the short code. The important part of this capstone is that the record belongs to a database file, not to the web process. Restart the API and the same code should still work.

## 1. Run the whole project

Install .NET 10, Bash and Python 3. From the repository root:

```bash
bash capstone-projects/csharp/01-url-shortener/check-local.sh
```

It builds in Release, starts a loopback HTTP server against an actual SQLite file, rejects invalid destinations, verifies 503 while a separate connection holds the writer lock, creates four codes concurrently, stops the API, checks the saved rows independently, and starts a new API process on that same file. The pass line confirms that all four old links still return the original destination. The test reads the redirect response but never follows it to the destination.

## 2. Trace the write path

`POST /links` takes a JSON object with a `destination`. The application accepts an absolute HTTP or HTTPS URI, rejects embedded credentials and input whitespace or controls, and bounds request and URL size. It creates a 12-character code from nine random bytes. The database's primary key is the authority for uniqueness: a conflicting insert does nothing and code generation retries at most five times. The concurrent test checks that successful writes remain distinct; it doesn't force two random candidates to collide. A new request can produce a new code for the same URL; creation is not idempotent.

[Links.cs](Links.cs) opens the SQLite file in each operation and uses parameterized SQL. Each successful insert commits as one atomic SQLite statement. A busy or locked file yields a temporary 503 rather than hanging indefinitely on the database lock. The capstone doesn't simulate a power failure, nor does it demonstrate persistence across disk loss.

## 3. Trace the read path

`GET /r/{code}` validates the shape, looks up the primary key, and returns 404 for an invalid or unknown code. A known code produces a 302 with the target in `Location`. This server does not fetch the target, and its responses default to `Cache-Control: no-store`. A 302 teaches a changeable redirect without committing the client to a permanent redirect; this example doesn't implement editing mappings.

## 4. Reproduce persistence by hand

From this directory:

```bash
work=$(mktemp -d)
printf 'Using database %s\n' "$work/links.db"
dotnet run --project LinkShortener.csproj -- "$work/links.db"
```

In a second terminal, set `origin` to the printed `LAB_URL` (replace the example port), then run:

```bash
origin=http://127.0.0.1:12345
curl --noproxy '*' -i -H 'Content-Type: application/json' \
  -d '{"destination":"https://example.com/trains/42"}' "$origin/links"
```

Copy the relative `Location` value. Request it using `curl --noproxy '*' -i "$origin/r/REPLACE_WITH_CODE"` without `-L`: expect a 302 and the original long address. Stop with Ctrl+C and restart with the same SQLite file from the first command. The loopback port can change; copy the new origin and reuse the same short path. When finished, stop the server and remove only your temporary directory.

## 5. Know where to take it next

A single SQLite file is simple for learning, and the primary key keeps reads cheap. An internet-facing service would need durable replicated storage or an explicit single-node availability decision, abuse controls, authentication and authorization for management, rate limits, retention, backup drills, metrics and a public hostname. This lab binds only to loopback. URL scheme validation is not a safety guarantee: a legitimate-looking HTTP(S) address can point to an untrusted destination. Don't expose the arbitrary redirect service as-is or treat short codes as access secrets.

**Practice:** If two concurrent inserts generate the same code, what keeps one destination from overwriting the other? The primary key makes the collision visible; the INSERT explicitly does nothing on that conflict. Only the unsuccessful caller tries a different code.
