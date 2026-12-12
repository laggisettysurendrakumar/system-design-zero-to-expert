# C# capstones

These are larger ASP.NET Core projects to attempt after the [C# labs](../../hands-on-labs/csharp/README.md). The [briefs and review gates](../README.md) define their expected behavior. Implementations will be linked here as each becomes runnable, with setup, tests, architecture decisions and recovery exercises.

1. [URL shortener with SQLite](01-url-shortener/README.md). Restart the API and verify existing redirects.
2. [Recoverable notification system](02-notification-system/README.md). Restart the worker after a real broker redelivery.
3. [Event-driven commerce](03-event-driven-commerce/README.md). Reject a payment, restart Inventory and verify one compensation.
4. [Production-oriented platform](04-distributed-platform/README.md). Exercise the gateway and restore into an isolated kind namespace.
