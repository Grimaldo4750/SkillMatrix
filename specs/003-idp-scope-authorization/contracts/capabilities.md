# Contract: Capabilities

New contract. Defines the permissions SkillMatrix enforces and the endpoint Gatekeeper's
catalog sync reads them from.

## 1. The catalog

Eleven capabilities. Coarse — one read and one write per resource group (Confirmed Decision
7). Bare, lowercase, dot-separated, matching the convention the suite already uses (Confirmed
Decision 9).

| Name | Group | Description | Endpoints |
|---|---|---|---|
| `self.read` | Self | Read one's own profile and one's own employee record | 2 |
| `org.read` | Organization | Read plants, areas, departments, job positions, levels, shifts, and production lines | 7 |
| `org.write` | Organization | Create, update, deactivate, activate, and delete organization catalogs | 14 |
| `people.read` | People | Read any employee record and assignment history | 1 |
| `people.write` | People | Create, update, deactivate, and activate employees, and link accounts to them | 5 |
| `competency.read` | Competency | Read skills, categories, courses, certification types, awareness topics, and requirements | 8 |
| `competency.write` | Competency | Create, update, deactivate, activate, and delete competency and training catalogs | 20 |
| `compliance.read` | Compliance | Read STPS compliance catalogs, mixed commissions, and document types | 8 |
| `compliance.write` | Compliance | Create, update, deactivate, activate, and delete compliance records | 15 |
| `risk.read` | Risk | Read risk impact levels, probability levels, and thresholds | 6 |
| `risk.write` | Risk | Create, update, deactivate, activate, and delete risk configuration | 3 |

**89 endpoints total.** The endpoint counts are documentation, not part of the published
payload.

### Deliberately not published

`evaluation.write` and `audit.read` exist in today's vocabulary and **no endpoint enforces
either**. Gatekeeper's sync documentation is explicit that an application's catalog names the
capabilities its code actually enforces; publishing an inert permission lets an administrator
assign it, see it in the matrix, and reasonably conclude it grants something. Each is added by
the feature that introduces its endpoints.

### Not a capability

`PeopleReadOrSelf` is an authorization policy satisfied by either `people.read` or
`self.read`. It is never published and never appears in a token.

## 2. `GET /api/v1/capabilities`

**Anonymous** (FR-055, Confirmed Decision 8). **Not tenant-scoped** (FR-059) — reference data
about the application, not about any organization's records.

Returns the raw array Gatekeeper's sync consumes, **not** the response envelope. The sync
accepts a raw list or a `BaseResponse`-wrapped one; the raw form is used because this endpoint
serves Gatekeeper rather than the SkillMatrix frontend, and the envelope exists for the latter.

```json
[
  { "name": "self.read", "description": "Read one's own profile and one's own employee record", "group": "Self" },
  { "name": "org.read",  "description": "Read plants, areas, departments, job positions, levels, shifts, and production lines", "group": "Organization" }
]
```

| Field | Type | Notes |
|---|---|---|
| `name` | string | Stable. Renaming one invalidates every role assignment already made against it. |
| `description` | string | Shown in the permission matrix; written for an administrator deciding whether to grant it. |
| `group` | string | Groups the matrix rows. |

### Guarantees

- **Single source** — projected from the same constants the authorization attributes use, so
  the catalog and the enforcement cannot drift (FR-057).
- **Stable ordering** — identical across repeated requests, so a repeated sync never reports
  spurious additions or removals (FR-058, SC-008).
- **Complete and exact** — every enforced capability, and nothing else (FR-056).

## 3. Gatekeeper configuration

Performed by the maintainer; full runbook in [spec.md](../spec.md#identity-provider-configuration-what-the-maintainer-performs-in-gatekeeper).

| Setting | Value |
|---|---|
| `catalog_source_url` | The deployment's `/api/v1/capabilities`, reachable from the Management API's network |
| `catalog_target_audience` | SkillMatrix's audience value |

Pressing Sync imports eleven capabilities. They are then assigned to roles in the matrix, and
those roles to users.

## 4. What SkillMatrix does not do

- **Does not read the assignment.** Which role holds which capability lives entirely in
  Gatekeeper. SkillMatrix sees only the result, in the `scope` claim.
- **Does not persist capabilities.** Constants in code, projected on request. Never a table.
- **Does not authorize the catalog endpoint.** Anonymous to begin with; whether it should
  require a machine token is under the maintainer's investigation, and is a configuration
  change rather than a redesign.
