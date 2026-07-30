# Uniform Catalog Operations

Every catalog resource exposes the same seven operations with the same shapes, except for five
resources that deliberately expose fewer — the two official STPS catalogs and the three risk
configuration resources. Per-resource fields, operations, rules, and scopes are in
[catalog-resources.md](./catalog-resources.md), which is authoritative where they differ.

`{resource}` below is the route segment; `{id}` is a UUIDv7.

---

## List — `GET /api/v1/{resource}`

Query parameters and the paged response are defined in [envelope.md](./envelope.md#paging-contract).

**Responses**: `Success` · `ValidationFailed` (bad paging or sort argument) · `Unauthenticated`
· `Forbidden`

---

## Read — `GET /api/v1/{resource}/{id}`

**Responses**: `Success` · `NotFound` · `Unauthenticated` · `Forbidden`

Every read response includes `id`, `isActive`, `createdOn`, and `rowVersion` alongside the
resource's own fields.

---

## Create — `POST /api/v1/{resource}`

Body carries the resource's own fields only — never `id`, `isActive`, `createdOn`, or
`rowVersion`.

```json
{
  "code": "PLT-JZ1",
  "name": "Juárez Plant 1",
  "legalName": "Componentes del Norte S.A. de C.V.",
  "rfc": "CNO980521AB1",
  "address": "Av. Tecnológico 1200, Ciudad Juárez, Chihuahua",
  "timeZoneId": "America/Ciudad_Juarez"
}
```

**Responses**: `Created` (payload is the created resource) · `ValidationFailed` · `Conflict`
(uniqueness) · `BusinessRuleViolation` (rule such as a critical skill without coverage) ·
`Unauthenticated` · `Forbidden`

---

## Update — `PUT /api/v1/{resource}/{id}`

Body carries the resource's own fields plus the `rowVersion` the caller read. Full
replacement; omitted optional fields are cleared.

```json
{
  "code": "PLT-JZ1",
  "name": "Juárez Plant 1",
  "legalName": "Componentes del Norte S.A. de C.V.",
  "rfc": "CNO980521AB1",
  "address": "Av. Tecnológico 1200, Ciudad Juárez, Chihuahua",
  "timeZoneId": "America/Ciudad_Juarez",
  "rowVersion": "AAAAAAAAB9E="
}
```

**Responses**: `Success` · `ValidationFailed` · `NotFound` · `Conflict` (uniqueness or
row-version mismatch) · `Forbidden` (edit of an immutable official field) ·
`BusinessRuleViolation` · `Unauthenticated`

---

## Deactivate — `POST /api/v1/{resource}/{id}/deactivate`

```json
{
  "reason": "Line decommissioned after the 2026 retooling.",
  "rowVersion": "AAAAAAAAB9E="
}
```

`reason` is required, 5 to 500 characters. It is written to the audit trail, never to the
entity, and never appears in a URL.

**Responses**: `Success` · `ValidationFailed` (missing reason) · `NotFound` · `Conflict`
(already inactive, or row-version mismatch) · `BusinessRuleViolation` (active dependents; the
payload lists the blocking references) · `Unauthenticated` · `Forbidden`

The blocking-dependents payload:

```json
{
  "responseCode": 105,
  "message": "error.catalog.hasActiveDependents",
  "data": {
    "blockingReferences": [
      { "entityType": "ProductionLine", "count": 3 },
      { "entityType": "JobPosition", "count": 1 }
    ]
  },
  "errors": null
}
```

---

## Activate — `POST /api/v1/{resource}/{id}/activate`

Same body as deactivate.

**Responses**: `Success` · `ValidationFailed` · `NotFound` · `Conflict` (already active, or
row-version mismatch) · `BusinessRuleViolation` (parent is inactive) · `Unauthenticated` ·
`Forbidden`

---

## Hard delete — `DELETE /api/v1/{resource}/{id}`

Exposed **only** on non-regulated catalog resources — see the delete-eligibility table in
[data-model.md](../data-model.md#delete-eligibility). No body. The row-version is supplied as
an `If-Match` header so the verb stays bodyless.

**Responses**: `NoContent` · `NotFound` · `Conflict` (row-version mismatch) ·
`BusinessRuleViolation` (`error.catalog.hasActiveDependents`, or
`error.catalog.regulatedRecordCannotBeHardDeleted` when the route is called on a regulated
resource) · `Unauthenticated` · `Forbidden`

The deletion still writes an `AuditEntry` with action `HardDeleted` and the final state as the
before-state, so the disappearance of the row is itself accounted for.

---

## Audit side effect

Every one of the five mutating operations writes exactly one `AuditEntry` row inside the same
transaction as the change. If the audit write fails, the whole operation is rolled back — an
unaudited mutation is not an acceptable outcome.

| Operation | Action | `beforeState` | `afterState` | `reason` |
|---|---|---|---|---|
| Create | `Created` | null | full snapshot | null |
| Update | `Updated` | full snapshot | full snapshot | null |
| Deactivate | `Deactivated` | full snapshot | full snapshot | required |
| Activate | `Activated` | full snapshot | full snapshot | required |
| Hard delete | `HardDeleted` | full snapshot | null | null |
