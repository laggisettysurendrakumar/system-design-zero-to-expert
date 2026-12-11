# API versioning

[Previous lesson](17-session-based-authentication.md) · [Module index](README.md)

**Design question** · How do you ship a new price format while old mobile apps still run?

An API contract includes field shape, meaning, errors, defaults and ordering. Adding a field can be compatible for tolerant readers. Changing an amount from rupees to paise in the same numeric field silently changes behavior. A version can live in a path or negotiated media type. Document which clients you support.

## Follow the request

Introduce an explicit amount-in-minor-units and currency representation. Keep the old representation on the old contract. Run both through one domain calculation so tax rounding stays consistent. Use contract tests for representative clients and track version usage before deprecation. Store enough precision to satisfy both contracts during migration.

## Practice

A mobile app rejects unknown enum values. Is adding a new payment status safe?

<details>
<summary>Worked answer</summary>

Only if the client contract permits unknown values and the deployed clients handle them. Test actual parsers. Map new internal states into old public states or release a new contract.

</details>

## Interview follow-up

What evidence supports retiring version one?

<details>
<summary>Compare your reasoning</summary>

Observed traffic by authenticated client version, an announced support window and a tested migration. Rare monthly integrations require a longer observation period than daily clients.

</details>

[Primary reading](https://google.aip.dev/185)
