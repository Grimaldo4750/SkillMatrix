# Catalog Resources

25 resources. Each exposes the seven operations in
[catalog-operations.md](./catalog-operations.md) unless the "Hard delete" column says
otherwise. Field types and validation rules are in [data-model.md](../data-model.md).

---

## Organization — read `org:read`, write `org:write`

| Route | Body fields | Parent filter | Hard delete | Resource rules |
|---|---|---|---|---|
| `plants` | `code`, `name`, `legalName`, `rfc`, `address`, `timeZoneId` | — | Rejected (regulated) | `code` unique globally; `timeZoneId` must be a known IANA zone |
| `areas` | `plantId`, `code`, `name`, `description` | `parentId` = plant | Allowed | `code` unique within plant |
| `departments` | `areaId`, `code`, `name`, `description` | `parentId` = area | Allowed | `code` unique within area |
| `production-lines` | `departmentId`, `code`, `name`, `description` | `parentId` = department | Allowed | `code` unique within department |
| `shifts` | `plantId`, `code`, `name`, `startTime`, `endTime` | `parentId` = plant | Allowed | `code` unique within plant; `crossesMidnight` derived and returned read-only |
| `job-positions` | `departmentId`, `code`, `name`, `description` | `parentId` = department | Allowed | `code` unique within department |
| `job-positions/{jobPositionId}/levels` | `code`, `name`, `ordinal` | nested route | Allowed | `code` and `ordinal` each unique within the job position; `ordinal` > 0 |

Additional read: `GET /api/v1/plants/{id}/obligations` → `{ activeHeadcount, mixedCommissionRequired, nom035ObligationSet }` where the obligation set is one of `Basic`, `Intermediate`, `Full`.

---

## People — read `people:read` (or `self:read` for one's own record), write `people:write`

| Route | Body fields | Parent filter | Hard delete | Resource rules |
|---|---|---|---|---|
| `employees` | `employeeNumber`, `firstName`, `paternalSurname`, `maternalSurname`, `curp`, `rfc`, `socialSecurityNumber`, `birthDate`, `hireDate`, `corporateEmail`, `jobPositionLevelId`, `productionLineId`, `shiftId` | `parentId` = production line | Rejected (regulated) | `curp` unique globally; `employeeNumber` unique within plant; creating an employee opens the first `EmployeeAssignment`; changing any of the three assignment fields on update closes the current assignment and opens a new one |

Additional operations:

- `GET /api/v1/employees/{id}/assignments` → the assignment history, most recent first.
- `POST /api/v1/employees/{id}/terminate` → body `{ terminationDate, reason, rowVersion }`;
  sets the termination date, closes the current assignment, and deactivates the employee.
  Audited as `Deactivated`.

A caller holding only `self:read` may call `GET /employees/{id}` and
`GET /employees/{id}/assignments` for their own record and receives `Forbidden` for any other.
"Their own record" is `ICurrentUser.EmployeeId` — the `EmployeeId` the simulated identity
configuration links to that caller's token (see `identity.md`). A `self:read`-only caller whose
token carries no `EmployeeId` receives `Forbidden` for every employee record, since there is
none that resolves as theirs.

---

## Competency — read `competency:read`, write `competency:write`

| Route | Body fields | Parent filter | Hard delete | Resource rules |
|---|---|---|---|---|
| `skill-categories` | `code`, `name`, `description` | — | Allowed | `code` unique globally |
| `skills` | `skillCategoryId`, `code`, `name`, `description`, `isCritical`, `expires`, `validityMonths`, `requiresCertification` | `parentId` = category | Allowed | `validityMonths` required and > 0 when `expires`; creating with `isCritical` true requires at least one coverage requirement in the same request |
| `skills/{skillId}/coverage-requirements` | `productionLineId`, `shiftId`, `minimumProficiency`, `minimumQualifiedHeadcount` | nested route | Allowed | unique on line + shift within the skill; deactivating the last one on a critical skill is rejected |
| `courses` | `code`, `name`, `description`, `durationHours`, `modality`, `thematicAreaId`, `specificOccupationId`, `isLegallyMandatory`, `validityMonths` | — | Allowed | `durationHours` > 0; thematic area and specific occupation required and must be active |
| `courses/{courseId}/skills` | `skillId`, `grantedProficiency` | nested route | Allowed | unique on skill within the course |
| `certification-types` | `code`, `name`, `issuerCategory`, `validityMonths`, `requiresDocument` | — | Allowed | `issuerCategory` one of `Internal`, `Conocer`, `ExternalBody` |
| `training-agents` | `kind`, `employeeId`, `legalName`, `rfc`, `stpsRegistrationNumber`, `registrationValidUntil` | — | Allowed | `employeeId` required when `Internal` and forbidden when `External`; the four external fields required when `External` and forbidden when `Internal` |
| `awareness-topics` | `code`, `name`, `description`, `appliesToAllEmployees`, `jobPositionIds` | — | Allowed | `jobPositionIds` required and non-empty when `appliesToAllEmployees` is false |
| `job-position-levels/{levelId}/requirements` | `skillId`, `minimumProficiency`, `isMandatory` | nested route | Allowed | unique on skill within the level; the skill must be active |

`minimumProficiency` and `grantedProficiency` accept `InTraining`, `Limited`, `Unassisted`,
`Owner`.

---

## STPS compliance — read `compliance:read`, write `compliance:write`

| Route | Body fields | Parent filter | Hard delete | Resource rules |
|---|---|---|---|---|
| `thematic-areas` | `englishLabel` only | — | Rejected (regulated) | `POST` is not exposed — the catalog is seeded; `PUT` accepts `englishLabel` and rejects any attempt to send `officialCode` or `officialName` with `Forbidden` |
| `specific-occupations` | `englishLabel` only | — | Rejected (regulated) | Same rule |
| `document-types` | `code`, `name`, `isLegallyRequired` | — | Allowed | `code` unique globally |
| `mixed-commissions` | `plantId`, `establishedOn`, `registrationIdentifier`, `validFrom`, `validTo` | `parentId` = plant | Rejected (regulated) | `isLegallyRequired` derived on create from plant headcount and returned read-only; only one `Active` commission per plant at a time |
| `mixed-commissions/{commissionId}/members` | `employeeId`, `representedSide`, `position`, `memberFrom`, `memberTo` | nested route | Rejected (regulated) | an employee may not hold two overlapping memberships in the same commission |

Additional operation:

- `POST /api/v1/mixed-commissions/{id}/activate-commission` → body `{ reason, rowVersion }`;
  transitions `Draft` → `Active`. Rejected with `BusinessRuleViolation` unless employer and
  worker representation counts are equal and there is exactly one president and exactly one
  secretary. Named distinctly from the record-level `activate` so the two are never confused.

---

## Risk configuration — read `risk:read`, write `risk:write`

| Route | Body fields | Parent filter | Hard delete | Resource rules |
|---|---|---|---|---|
| `risk-probability-levels` | `name`, `description`, `colorToken` | — | Not exposed | **List, read, and update only.** Seeded at exactly five rows; `value` is immutable. No create, deactivate, activate, or delete, so the 5×5 matrix can never be left incomplete |
| `risk-impact-levels` | `name`, `description`, `colorToken` | — | Not exposed | Same rules |
| `risk-thresholds` | see the set operation below | — | Not exposed | **List, read, and whole-set replacement only.** Validated as a set: the union of ranges must cover 1–25 with no gap and no overlap |

The three risk resources deliberately break the uniform seven-operation shape. The scales are
fixed at five levels by the maintainer's decision, and the threshold set is only ever valid as
a whole, so any per-record create or delete would be an operation whose only possible outcome
is an invalid configuration.

- `PUT /api/v1/risk-thresholds` → body `{ thresholds: [ ... ], rowVersions: [ ... ] }` replaces
  the whole set atomically and is the only way to reshape it.

---

## Scope summary

| Resource group | Employee | Supervisor | Evaluator | TrainingAdmin | SystemAdmin |
|---|---|---|---|---|---|
| Organization | — | read | read | read | read + write |
| People | own record only | read | read | read + write | read + write |
| Competency | — | read | read | read + write | read + write |
| STPS compliance | — | read | read | read + write | read + write |
| Risk configuration | — | read | read | read | read + write |
| `/me` | yes | yes | yes | yes | yes |

The Employee role holds `self:read` and nothing else. It has no catalog read access of any
kind: its reach is its own employee record, its own assignment history, and `/me`. This table
is authoritative; the spec's endpoint section states the same rule.
