# Stateful and stateless systems

[Previous reading](../01-foundations/10-single-points-of-failure.md) · [Module](README.md)

## What it means

**State** is information the system remembers and needs later. A **stateful worker** keeps information it needs from an earlier interaction, so a later request may depend on reaching that worker or recovering its state. A **stateless worker** can handle the next request using the request itself and any shared services it can reach. The application can still keep durable records in a database.

## Why it matters

Requests may reach different workers, and any worker may restart. Choosing where state lives determines whether work survives that restart, whether you can add a new worker easily and how two simultaneous changes are reconciled. Classify what can be recreated and what the system has promised to remember before choosing a storage location.

## Apply the concept

**Can the next request go to any healthy worker?**

Think of a numbered cloakroom ticket. Any attendant can use it because the storage area and claim records are shared. A copied digital ticket also needs an ownership check.

### Move a cart safely

In a process-local cart, worker A stores items in memory. A later request reaches B and sees an empty cart. Sticky routing sends a buyer back to A, but a restart still loses the items.

Give the client an opaque cart identifier. Authenticate the buyer and check ownership. Load the shared cart with a version. Save changes only if the version still matches. If two tabs start from version 7, the first saves version 8 and the second must reload or merge. Blindly replacing the cart loses an update.

A shared store adds a network hop and a failure dependency. Cache disposable catalog data locally. Keep acknowledged purchases durable. A long-lived socket still has local connection state, so reconnect using a last-seen event position.

```mermaid
flowchart LR
    A["Browser with cart ID"] --> B["Any healthy worker"]
    B --> C["Versioned cart store"]
```

## A quiz that survives a refresh

A quiz app keeps the current question in worker A’s memory. After a refresh the load balancer sends the student to worker B. B has no record of the previous answers. Pinning the student to A works until A restarts. Instead, persist answers under an attempt ID and let any worker load them after checking the student’s identity.

Suppose two tabs both read revision 4. The first writes answer C and advances to revision 5. The other tries to replace revision 4 with answer B. A conditional write succeeds only when the stored revision is still 4. On conflict, send the current answer back and ask which edit to keep. Each request handler can be replaceable even though the quiz has durable state.

**Make a prediction.** What can safely disappear on a worker restart?

<details>
<summary>Compare your reasoning</summary>

A cached question explanation that can be reloaded. An answer already acknowledged as saved needs the durability promised to the student. Specify the acknowledgement point before choosing where state lives.

</details>

## Check your reasoning

Stop worker A after adding an item. Retry through B and then submit two concurrent changes to the same version.

<details>
<summary>Worked solution</summary>

B should return the item after authenticating its owner. Exactly one conditional update should succeed at the old version. Reload and apply the second intent if it is still valid.

</details>

## Interview follow-up

When should we deliberately keep state on a worker?

<details>
<summary>Compare your answer</summary>

A live game room can benefit from a single ordered event loop. Define how clients find the owner, how to recover its state and how to prevent two owners during transfer.

</details>

[Further reading · Load balancing in the datacenter](https://sre.google/sre-book/load-balancing-datacenter/)
