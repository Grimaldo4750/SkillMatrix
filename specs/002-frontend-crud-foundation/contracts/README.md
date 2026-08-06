# Contracts — Frontend CRUD Foundation

This feature consumes an API it does not define. The authoritative contract for every request
and response shape this frontend depends on lives in `001-training-backend-foundation/contracts/`:

- [envelope.md](../../001-training-backend-foundation/contracts/envelope.md) — the response
  envelope shape, the `ResponseCode`-to-HTTP mapping, paging parameters, and the full list of
  translation keys this feature must have an `en-US` and `es-MX` string for.
- [identity.md](../../001-training-backend-foundation/contracts/identity.md) — the bearer-token
  presentation rule, the scope vocabulary, and the five role bundles this feature's sign-in
  screen offers.
- [catalog-operations.md](../../001-training-backend-foundation/contracts/catalog-operations.md) —
  the seven uniform operations (list, read, create, update, deactivate, activate, delete) every
  screen in this feature is built against.
- [catalog-resources.md](../../001-training-backend-foundation/contracts/catalog-resources.md) —
  the field set, parent filter, hard-delete rule, and resource-specific business rule for each
  of the 25 resource groups.

What follows are the contracts this feature *does* introduce, on the frontend's own side of
that boundary:

- [session.md](./session.md) — the sign-in/session contract: how a role is selected, how its
  token reaches the API, how the session survives a reload, and how it ends.
- [i18n-keys.md](./i18n-keys.md) — how this feature's own UI-authored strings are namespaced
  under `page.*`, and how they sit alongside the backend's `response.*`/`validation.*`/`error.*`
  keys in the same locale files.
