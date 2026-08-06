# Phase 1 Data Model: Frontend CRUD Foundation

**Date**: 2026-08-01 | **Plan**: [plan.md](./plan.md) | **Spec**: [spec.md](./spec.md)

This feature persists no data of its own. The 25 domain entities it displays and edits are
already fully defined in `001-training-backend-foundation/data-model.md` and exposed exactly as
described in that feature's `contracts/catalog-resources.md` and `contracts/catalog-operations.md`
— this document does not repeat their fields. What follows is new to this feature: the one
client-side entity it introduces, and the navigation/scope model that drives FR-005–FR-007.

---

## Session (client-side only)

Held in `sessionStorage`, never sent anywhere but as the `Authorization: Bearer` header on API
requests.

| Field | Type | Notes |
|---|---|---|
| `role` | one of `Employee`, `Supervisor`, `Evaluator`, `TrainingAdmin`, `SystemAdmin` | Selected on the sign-in screen; persisted alongside the rest of the entry |
| `token` | `string` | The opaque bearer token mapped to `role` via a `VITE_SIMULATED_TOKEN_*` environment variable; never hardcoded in source |
| `userId` | `string` | Fetched from `GET /api/v1/me` at sign-in and cached in this entry; not re-fetched on a reload |
| `displayName` | `string` | From `GET /api/v1/me` at sign-in, cached |
| `department` | `string` | From `GET /api/v1/me` at sign-in, cached |
| `employeeId` | `Guid \| null` | From `GET /api/v1/me` at sign-in, cached; present only for a token linked to an `Employee` row (added to the backend's `CurrentUserResult` during this feature's implementation — see research.md) |
| `scopes` | `string[]` | From `GET /api/v1/me`; the single source of truth for every visibility decision in this feature — never re-derived from a locally duplicated role table |

**Lifecycle**: created when a role is picked and `GET /api/v1/me` succeeds; read back from
`sessionStorage` on every app load to restore a session without a new sign-in; destroyed on
sign-out or on any response carrying `Unauthenticated`.

---

## Navigation and scope-guard model

Each sidebar section and each per-record action checks the active session's `scopes` against
the table below before rendering, per FR-005 and FR-006. Route access (FR-007) is guarded
identically for direct navigation. Scope names and their grants are defined authoritatively in
`001-training-backend-foundation/contracts/identity.md`; this table only maps them onto this
feature's screens.

| Sidebar section | Resources | Read scope | Write scope | Notes |
|---|---|---|---|---|
| Organization | Plants, Areas, Departments, Production Lines, Shifts, Job Positions, Job Position Levels | `org:read` | `org:write` | Plants have no delete control (FR-009); all others have create/edit/deactivate/activate/delete |
| People | Employees, assignment history | `people:read` (or `self:read` for one's own record) | `people:write` | A `self:read`-only session sees no list, only its own record (FR-015) |
| Competency | Skill Categories, Skills, Skill Coverage Requirements, Courses, Course Skills, Certification Types, Training Agents, Awareness Topics, Job Position Requirements | `competency:read` | `competency:write` | Full CRUD on every resource in this group |
| Compliance | Thematic Areas, Specific Occupations, Document Types, Mixed Commissions, Mixed Commission Members | `compliance:read` | `compliance:write` | Thematic Areas and Specific Occupations have no create/delete control (FR-019); Mixed Commissions add the distinct formal-activation action (FR-021, FR-022) |
| Risk | Risk Probability Levels, Risk Impact Levels, Risk Thresholds | `risk:read` | `risk:write` | Levels have edit only, no create/deactivate/delete (FR-023); Thresholds is a single replace-the-set screen (FR-024) |

**Role-to-section visibility**, derived from `identity.md`'s role bundles (restated here only
as the consequence of the table above, not as a second source of truth):

| Role | Sections visible |
|---|---|
| `Employee` | None of the five catalog sections (holds only `self:read`); reaches only its own profile/assignment view |
| `Supervisor` | Organization, People (read-only), Competency, Compliance, Risk — all read-only, no write controls rendered anywhere |
| `Evaluator` | Same as Supervisor (the one additional scope it holds, `evaluation:write`, guards no screen in this feature) |
| `TrainingAdmin` | Organization, People, Competency, Compliance — full read/write; Risk read-only |
| `SystemAdmin` | Every section, full read/write |

---

## Per-resource screen contract

Every catalog resource group's list/detail/create/edit screens follow one of five shapes,
matching the operation set `catalog-operations.md` and `catalog-resources.md` define for it.
The screen components consume these shapes uniformly through `src/features/*/[resource].queries.ts`
and `[resource].schema.ts`, so no per-resource screen invents its own contract:

1. **Full catalog** (list, detail, create, edit, deactivate, activate, delete): every resource
   in Organization (except Plants), Competency, and Document Types.
2. **No hard delete** (list, detail, create, edit, deactivate, activate): Plants, Employees
   (plus terminate, see below), Mixed Commissions (plus formal activation), Mixed Commission
   Members.
3. **Official catalog** (list, detail, edit label only, deactivate, activate — no create, no
   delete): Thematic Areas, Specific Occupations.
4. **Fixed-scale level** (list, detail, edit — no create, no deactivate, no delete): Risk
   Probability Levels, Risk Impact Levels.
5. **Whole-set replace** (list, detail of the current set, one save action that replaces the
   entire set): Risk Thresholds.

Employees additionally expose `terminate` (termination date + reason, distinct from
`deactivate`'s reason-only shape) and a read-only assignment-history sub-view, per FR-012 and
FR-014.
