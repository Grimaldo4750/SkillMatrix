# Response Envelope

Every response, successful or failed, is wrapped. Principle VII.

## Shape

```json
{
  "responseCode": 0,
  "message": "response.success",
  "data": { },
  "errors": [
    { "field": "curp", "message": "validation.employee.curp.invalidStructure" }
  ]
}
```

- `responseCode` — the stable integer from the constitutional enum. Never renumbered.
- `message` — a translation key. Never a human-readable sentence.
- `data` — the payload, or null.
- `errors` — field-level errors, or null. `field` is the camelCase request property path.

## Response codes and HTTP mapping

Fixed by the constitution; reproduced here because the contract depends on it.

| ResponseCode | Value | HTTP | Used in this feature for |
|---|---|---|---|
| `Success` | 0 | 200 | Read, list, update, deactivate, activate |
| `Created` | 1 | 201 | Create |
| `NoContent` | 3 | 204 | Hard delete |
| `ValidationFailed` | 100 | 400 | Field-level validation failure |
| `Unauthenticated` | 101 | 401 | Missing or unrecognized token |
| `Forbidden` | 102 | 403 | Token lacks a required scope; edit of official catalog text |
| `NotFound` | 103 | 404 | Unknown identifier |
| `Conflict` | 104 | 409 | Uniqueness violation; row-version mismatch; already-inactive record |
| `BusinessRuleViolation` | 105 | 422 | Blocking dependents; commission parity; hard delete of a regulated record |
| `UnexpectedError` | 500 | 500 | Unhandled failure, translated in middleware |
| `DependencyUnavailable` | 501 | 503 | File storage root unreachable |

`Accepted` (2) and `RateLimited` (106) are not produced by this feature.

## Error message keys

Keys follow `validation.[resource].[field].[rule]` for field errors and
`error.[resource].[rule]` for business-rule failures. Examples used in this feature:

```text
validation.plant.code.required
validation.plant.rfc.invalidStructure
validation.employee.curp.invalidStructure
validation.employee.curp.notUnique
validation.skill.validityMonths.requiredWhenExpires
validation.course.durationHours.mustBePositive
validation.trainingAgent.stpsRegistrationNumber.requiredWhenExternal
error.catalog.hasActiveDependents
error.catalog.regulatedRecordCannotBeHardDeleted
error.catalog.recordAlreadyInactive
error.catalog.rowVersionMismatch
error.mixedCommission.representationNotBalanced
error.mixedCommission.presidentAndSecretaryRequired
error.riskThreshold.uncoveredScoreRange
error.riskThreshold.overlappingScoreRange
error.officialCatalog.officialFieldsAreImmutable
```

Every key must exist in both locale files on the frontend. The API never emits a sentence.

## Paging contract

List responses put the page in `data`:

```json
{
  "responseCode": 0,
  "message": "response.success",
  "data": {
    "items": [ ],
    "totalCount": 137,
    "pageIndex": 0,
    "pageSize": 50
  },
  "errors": null
}
```

Query parameters accepted by every list endpoint:

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `pageIndex` | int | 0 | Zero-based |
| `pageSize` | int | 50 | Maximum 200 |
| `search` | string | none | Case-insensitive contains over `name` and `code` |
| `isActive` | bool | none | Omitted returns both states |
| `parentId` | Guid | none | Present only on resources that have a parent |
| `sortBy` | string | `name` | One of `name`, `code`, `createdOn` |
| `sortDirection` | string | `asc` | `asc` or `desc` |
