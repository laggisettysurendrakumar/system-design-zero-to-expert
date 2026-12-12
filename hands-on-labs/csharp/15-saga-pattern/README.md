# Lab 15: Implement a recoverable C# booking saga

A saga coordinates steps that commit independently. Here one database owns booking stock and another database records a **synthetic** payment decision. A decline releases stock in a new transaction instead of undoing history. The databases are separate logical stores on one local PostgreSQL server: this demonstrates transaction boundaries, not independent service availability. No payment API is contacted.

Start with the [Saga Pattern lesson](../../../06-distributed-systems/13-saga-pattern.md).

## 1. Run with Docker Compose v2 and Bash

```sh
bash hands-on-labs/csharp/15-saga-pattern/check-local.sh
```

The console asserts approval, compensation after a decline, repeated attempts, interruption after a reserve, payment decision or release commits, and sold-out behavior that avoids payment. The disposable fixture is cleaned up after the run.

## 2. Follow the workflow and its evidence

1. [Program.cs](Program.cs) persists the order identity, expected decision fixture, and a pending state. Reusing the same ID with different input is rejected.
2. The inventory transaction inserts an idempotent hold and checks the stock decrement. When stock is not available, rollback removes the provisional hold.
3. The orchestrator checkpoints the hold, reads the separately committed payment fixture, and confirms only after approval. There is no transaction spanning both databases.
4. A decline changes an unreleased hold and restores its unit in one atomic inventory statement. Repeating that release has no extra effect.
5. An interruption can occur before the workflow writes its next state. The test creates a new coordinator object in the same process, not an OS process restart. With no in-memory workflow state, it recovers using persisted data and the same step identities.

## 3. Bound the claim

The exercise uses one orchestrator at a time. It does not implement concurrent coordinator fencing, timed reservations, provider settlement, or a real networked payment service. A production saga must distinguish decline from uncertain success; compensation should not run while a payment could still have succeeded. Observe pending age, compensation attempts and reconciliation gaps. A business compensation is a new authorized action, not a time machine.

**Practice:** A timeout hides the provider's payment response. Why is it unsafe to release stock immediately? The charge could already have succeeded. Recover the provider outcome with the original operation identity, then choose confirmation or compensation.
