# Contracts: Gatekeeper IdP Authorization & Tenant Isolation

Contracts this feature establishes or replaces. Each is normative; where one contradicts a
contract from feature 001 or 002, this feature's version supersedes it and the superseded
document is noted.

| Contract | Covers | Supersedes |
|---|---|---|
| [identity.md](identity.md) | Token validation, capability enforcement, the caller-profile endpoint at v1 and v2, the association endpoints | `001-training-backend-foundation/contracts/identity.md` for the token and enforcement model. Its `GET /api/v1/me` shape is **not** superseded — it continues to be served unchanged. |
| [tenancy.md](tenancy.md) | Tenant resolution order, isolation guarantees, cross-tenant administration | — (new) |
| [capabilities.md](capabilities.md) | The eleven published capabilities and the catalog endpoint Gatekeeper syncs | — (new) |
| [session.md](session.md) | Frontend PKCE flow, session shape, route and action guards | `002-frontend-crud-foundation/contracts/session.md` in full |

Unchanged and still governing: the response envelope
(`001-training-backend-foundation/contracts/envelope.md`) and the catalog operation shapes
(`001-training-backend-foundation/contracts/catalog-operations.md`). This feature changes who
may call an endpoint and which records they see, never the shape of a catalog response.
