# Contract: Identity

Supersedes `001-training-backend-foundation/contracts/identity.md` in full. The simulated
identity scaffold it described ceases to exist.

## 1. The token

Every protected request carries `Authorization: Bearer <access token>` issued by Gatekeeper.

**Validation** — all four must hold, or the request is unauthenticated:

| Check | Requirement |
|---|---|
| Signature | RS256, against a key discovered from the issuer's `/.well-known/openid-configuration` |
| Issuer | equals the configured Gatekeeper issuer |
| Audience | equals SkillMatrix's configured audience — **enforced only once stamping is confirmed**, see §6 |
| Lifetime | not expired |

Signing keys are cached from issuer metadata. The identity provider is **not** contacted per
request.

**Claims consumed**:

| Claim | Use | Absent |
|---|---|---|
| `sub` | The caller's identifier. Written to the audit trail; resolves the associated employee. | Unauthenticated |
| `name` | Display name. Written to the audit trail. | Empty display name |
| `email` | Returned by `/me`. | Empty |
| `tenant_id` | The caller's tenant. See [tenancy.md](tenancy.md). | Tenant unresolved |
| `scope` | Granted capabilities, **space-delimited within one claim value**. | No capability |
| `super_admin` | `"true"` marks a global administrator. | Not a global administrator |

Claim names are read exactly as Gatekeeper emits them; inbound claim-type mapping is
disabled. Any other claim, including `role` and `is_tenant_admin`, is **ignored for
authorization** (FR-016).

## 2. Capability enforcement

The `scope` claim is a single space-delimited string, per RFC 6749 and per Gatekeeper's own
sample token. It is split on spaces, and each segment is a capability name.

- A segment matching a known capability grants it.
- A segment matching nothing is ignored — an unknown scope never widens access (FR-017).
- Each endpoint requires exactly one capability (FR-018).

**Combined policy.** `GET /api/v1/employees/{id}` is reachable with either `people.read` or
`self.read`. A caller holding only `self.read` is narrowed by the handler to the employee
their account is associated with; any other identifier is refused as `Forbidden` (FR-020).
This is a policy name, not a capability, and is never published in the catalog.

## 3. Failure responses

Both are the standard envelope, matching what the scaffold produced, so no consumer sees a
shape change.

| Condition | `ResponseCode` | HTTP | Message key |
|---|---|---|---|
| No token, malformed, wrong issuer, wrong audience, expired | `Unauthenticated` (101) | 401 | `error.identity.unauthenticated` |
| Valid token, required capability absent | `Forbidden` (102) | 403 | `error.identity.forbidden` |
| Malformed `X-Tenant-ID` | `ValidationFailed` (100) | 400 | `error.tenant.invalid` |
| Tenant required, none resolved | `Forbidden` (102) | 403 | `error.tenant.unresolved` |

A stack trace, provider error, or raw exception text never appears in any of them.

## 4. The caller-profile endpoint

Two versions are served. **Nothing published is broken** (FR-060). Both require `self.read`
and both resolve from the same handler.

### `GET /api/v2/me` — current

The shape the frontend targets.

```json
{
  "responseCode": 0,
  "message": "response.success",
  "data": {
    "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "displayName": "John Doe",
    "email": "john.doe@acme.com",
    "tenantId": "f0e1d2c3-b4a5-6789-0abc-def123456789",
    "employeeId": null,
    "department": null,
    "capabilities": ["self.read", "org.read"],
    "isGlobalAdministrator": false
  },
  "errors": null
}
```

| Field | Source | Null when |
|---|---|---|
| `userId` | `sub` | never |
| `displayName` | `name` (FR-051) | never |
| `email` | `email` | never |
| `tenantId` | resolved tenant | global administrator with none nominated |
| `employeeId` | `EmployeeIdentity` lookup on `sub` | **no association exists** |
| `department` | associated employee's department (FR-052) | **no association exists** |
| `capabilities` | `scope`, split | never (may be empty) |
| `isGlobalAdministrator` | `super_admin` | never |

### `GET /api/v1/me` — preserved

Feature 001's field set, unchanged. No field removed, no type narrowed (FR-061).

```json
{
  "responseCode": 0,
  "message": "response.success",
  "data": {
    "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "displayName": "John Doe",
    "department": "",
    "employeeId": null,
    "scopes": ["self.read", "org.read"],
    "isSimulated": false
  },
  "errors": null
}
```

| v1 field | After the cutover |
|---|---|
| `userId` | `sub` |
| `displayName` | `name` |
| `department` (non-null string) | associated employee's department, or `""` when no association — which is exactly what the scaffold returned when the department claim was absent, so the semantic is unchanged |
| `employeeId` (nullable) | resolved through the association; **already nullable in v1**, so nothing narrows |
| `scopes` | the split `scope` claim |
| `isSimulated` | `false` — the in-contract way to signal the identity provider has arrived, without removing a published field |

**One behavioural change inside the unchanged shape**, stated rather than glossed: the values
in `scopes` move from the scaffold's colon form (`org:read`) to the published capability names
(`org.read`). SkillMatrix no longer mints scope names — Gatekeeper does. The field, its name,
and its type are unchanged; the domain of its values follows the new authority, and the only
alternative would be translating names SkillMatrix does not own.

### Both versions

**A null `employeeId` is a normal outcome, not an error** (FR-044). The response is `Success`.
The caller has an account and no personnel record, and the frontend explains that rather than
failing.

## 5. Association endpoints

Both require `people.write` (FR-045). Both are audited (FR-048).

### `PUT /api/v1/employees/{employeeId}/identity`

```json
{ "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890" }
```

| Outcome | `ResponseCode` | HTTP |
|---|---|---|
| Association created | `Created` (1) | 201 |
| Employee not found, or in another tenant | `NotFound` (103) | 404 |
| Employee already associated | `Conflict` (104) | 409 |
| User already associated with another employee | `Conflict` (104) | 409 |

### `DELETE /api/v1/employees/{employeeId}/identity`

No body. Removes the association; the employee record is untouched (FR-047).

| Outcome | `ResponseCode` | HTTP |
|---|---|---|
| Association removed | `NoContent` (3) | 204 |
| Employee or association not found | `NotFound` (103) | 404 |

Both routes stay on **v1**: a new endpoint breaks no consumer, so it needs no new version
(FR-062).

### Exposure on the employee resource

`GET /api/v1/employees/{id}` gains `identityUserId` — the associated Gatekeeper user, or null
(FR-049). Additive, so it stays on v1; no existing field changes.

## 6. Audience enforcement sequencing

Gatekeeper stamps `aud` on user tokens only once the application's catalog target audience is
configured, and its own documentation warns that enforcement is all-or-nothing: enabling it
before stamping rejects every token, interactive sign-ins included.

Therefore audience validation ships **behind configuration**, disabled, and is enabled only
after one issued token is decoded and confirmed to carry the audience. Sessions established
before the audience was configured must sign in again once enforcement is on; this is
expected, not a defect.

## 7. Prohibited

Unchanged from Principle X, and now unconditional with the scaffold gone:

- No password storage, credential verification, token issuance, or bespoke session handling.
- No user, role, permission, or tenant table.
- No bearer token validated against local configuration.
- No authorization decision from any claim but `scope` — except `super_admin`, which selects
  the tenant a request runs in and never grants a capability.
