# Identity Contract (Simulated)

**Temporary.** Removed in full by the identity-provider specification. Permitted by Principle X
as amended on 2026-07-28, with the sunset conditions restated below.

## Token presentation

`Authorization: Bearer <token>`

The token is an opaque string matched against the configured set. It is not signed, not
parsed, and never minted from credentials. A token that is absent or not in the set resolves to
`Unauthenticated`.

## Configuration

One section, excluded from version control, supplied through user secrets in development and
environment variables elsewhere.

```json
{
  "SimulatedIdentity": {
    "Enabled": true,
    "Tokens": [
      {
        "Token": "<opaque value, not committed>",
        "UserId": "sim-employee-001",
        "DisplayName": "Simulated Employee",
        "Department": "Assembly",
        "EmployeeId": "<Id of the Employee row this token represents, optional>",
        "Scopes": [ "self:read" ]
      }
    ]
  }
}
```

`EmployeeId` links a token to one `Employee` row so `self:read` has something concrete to
resolve against — the identifier space of the (future, real) identity provider and the
identifier space of the `Employee` table are otherwise never joined (see Actor attribution,
below). It is optional: only a token meant to exercise `self:read` needs it, and every other
role bundle may leave it unset. `ICurrentUser.EmployeeId` surfaces it; a caller whose token
carries no `EmployeeId` and who holds only `self:read` can reach `GET /api/v1/me` but no
employee record.

**Startup rules**:

- When `Enabled` is true and the hosting environment is Production, the application fails to
  start with an explicit configuration error.
- When `Enabled` is true and any token value is empty or duplicated, startup fails.
- When `Enabled` is false, no authentication scheme is registered and every protected endpoint
  resolves to `Unauthenticated`.

## Scope vocabulary

| Scope | Grants |
|---|---|
| `self:read` | Read one's own employee record and `/me` |
| `org:read` | Read organization catalogs |
| `org:write` | Create, update, deactivate, activate, hard delete organization catalogs |
| `people:read` | Read any employee and assignment history |
| `people:write` | Create, update, deactivate, activate employees |
| `competency:read` | Read competency and training catalogs |
| `competency:write` | Write competency and training catalogs |
| `evaluation:write` | Record skill evaluations *(reserved; no endpoint in this feature)* |
| `compliance:read` | Read STPS compliance catalogs |
| `compliance:write` | Write STPS compliance catalogs |
| `risk:read` | Read risk configuration |
| `risk:write` | Write risk configuration |
| `audit:read` | Read the audit trail *(reserved; no endpoint in this feature)* |

## Role bundles

A role is nothing but a named set of scopes. The identity provider is scope-based, so a
customer may later define its own bundle — for example merging TrainingAdmin with Evaluator —
without any change to this API.

| Role | Scopes |
|---|---|
| `Employee` | `self:read` |
| `Supervisor` | `self:read`, `org:read`, `people:read`, `competency:read`, `compliance:read`, `risk:read` |
| `Evaluator` | Supervisor's scopes plus `evaluation:write` |
| `TrainingAdmin` | Supervisor's scopes plus `people:write`, `competency:write`, `compliance:write` |
| `SystemAdmin` | All scopes |

## `GET /api/v1/me`

Returns the caller as resolved from the token. Requires the `self:read` scope, which every one
of the five role bundles holds — so the endpoint declares a scope like every other endpoint,
per FR-015, rather than being an unscoped exception.

```json
{
  "responseCode": 0,
  "message": "response.success",
  "data": {
    "userId": "sim-training-admin-001",
    "displayName": "Simulated Training Administrator",
    "department": "Human Resources",
    "employeeId": null,
    "scopes": [ "self:read", "org:read", "people:read", "people:write", "competency:read",
                "competency:write", "compliance:read", "compliance:write", "risk:read" ],
    "isSimulated": true
  },
  "errors": null
}
```

`isSimulated` is always true while this scaffold is in place. It exists so the frontend can
render the "sign in as" role switcher and so its removal is a visible, breaking signal when the
real identity provider arrives.

## Actor attribution

`ICurrentUser` exposes `UserId`, `DisplayName`, `Department`, and `Scopes`. The audit pipeline
behavior reads `UserId` and `DisplayName` from it and writes them onto every `AuditEntry` row.
There is no foreign key from `AuditEntry` to any employee — the actor is an identity-provider
subject, and the two identifier spaces are never joined. The instructor or evaluator recorded on
an evidentiary record is a separate, real `Employee` or `TrainingAgent` reference with a proper
foreign key.
