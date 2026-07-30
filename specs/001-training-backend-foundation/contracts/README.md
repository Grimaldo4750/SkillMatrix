# Contracts: Training Backend Foundation

The API surface of this feature. These documents are the hand-written source of truth; the
OpenAPI document itself is generated at build time by the .NET 10 OpenAPI support and is not
maintained by hand.

| Document | Covers |
|---|---|
| [envelope.md](./envelope.md) | The uniform response envelope, response codes, error shape, and paging contract |
| [identity.md](./identity.md) | The simulated bearer-token contract, the scope vocabulary, and the five role bundles |
| [catalog-operations.md](./catalog-operations.md) | The seven operations every catalog resource exposes, with request and response shapes |
| [catalog-resources.md](./catalog-resources.md) | The 25 catalog resources: route, fields, rules, and required scopes |

## Conventions

- All routes live under `/api/v1/`.
- All request and response bodies are JSON with camelCase property names.
- All instants are UTC and serialized with an offset of zero. The backend performs no time-zone
  conversion; the caller renders in the time zone of the plant the record belongs to.
- Identifiers are UUIDv7 values serialized as strings.
- A `reason` is free text and never appears in a URL or query string.
- Every mutating request that targets an existing record carries the `rowVersion` the caller
  read. A mismatch resolves to `Conflict`.
