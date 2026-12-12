# Lab 10: Watch PostgreSQL stream writes to a standby

Run two actual PostgreSQL 17 nodes. A C# console app writes a marker to the primary, verifies it on the standby, then observes the standby catch up after a short interruption. This is asynchronous streaming replication on a disposable local network, not automatic failover or a backup drill.

Read the [database replication lesson](../../../04-databases-and-storage/10-database-replication.md). Install Docker Compose v2 and Bash. No database port is published to the host. The simple credentials and non-TLS connections are for this isolated exercise only.

## 1. Run and interpret

From the repo root:

```sh
bash hands-on-labs/csharp/10-postgres-replication/check-local.sh
```

Expected: a marker becomes visible on the standby; a write to the standby fails with SQLSTATE 25006; the primary accepts a second marker while the standby is stopped; that marker appears after restart and replay. The elapsed poll time is an observation, not a production lag benchmark.

## 2. Trace the setup

1. [The primary init script](init-primary.sh) creates the marker table and a dedicated synthetic replication role. The private Compose service has no host mapping.
2. [The standby script](standby.sh) uses `pg_basebackup -X stream -R` to take a base copy and persist recovery connection settings. On a normal stop/start, it uses its existing data directory instead of rebuilding. Removing the temporary container erases that standby's filesystem.
3. The primary ships **WAL**, PostgreSQL's write-ahead log, to the standby. The standby is in recovery and applies changes. Replica visibility can lag acknowledgement by the primary.
4. [Program.cs](Program.cs) checks which node is primary and which is in recovery, then polls a marker with a 15-second cancellation budget passed through to each query. [The shell check](check-local.sh) controls when the standby is stopped and restarted.

## 3. Reason about recovery

The retained WAL is sufficient for a short, tiny local outage. A longer interruption or heavy writes can exceed retention; production may need slots, archives or rebuilding a standby under a defined policy. This lab never promotes the standby or asserts zero data loss. Promotion must include correct writer fencing, verified recovery point, and a failback design. A replica can reproduce bad writes and is not itself a replacement for separately recoverable backups.

**Practice:** Why can a customer see a confirmation on one node and no booking on another? If the primary acknowledged a write before the standby replayed it, a follower can serve an older view. Use a documented freshness path for confirmation, or wait for verified replica progress instead of guessing.

[PostgreSQL 17 standby and streaming replication](https://www.postgresql.org/docs/17/warm-standby.html)
