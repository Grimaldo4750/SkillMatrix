# Phase 1 Data Model: Gatekeeper IdP Authorization & Tenant Isolation

**Feature**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **Date**: 2026-08-05

Two structural changes: one new entity, and a tenant column across the model. Nothing else
about any entity's own data changes.

---

## 1. New entity — `EmployeeIdentity`

Schema `People`, table `EmployeeIdentities`. Associates one employee with one Gatekeeper user
(FR-039).

| Member | Type | Null | Notes |
|---|---|---|---|
| `EmployeeId` | `Guid` | no | **Primary key and foreign key** to `People.Employees.Id`. Shared key, so an employee can have at most one association (FR-040) by construction. Delete behaviour `Restrict`. |
| `UserId` | `Guid` | no | The Gatekeeper `sub`. Unique within a tenant (FR-041). |
| `TenantId` | `Guid` | no | Owning tenant. See §2. |
| `IsActive` | `bool` | no | Entity base contract. |
| `RowVersion` | `byte[]` | no | Entity base contract, concurrency token. |
| `CreatedOn` | `DateTimeOffset` | no | Entity base contract, stamped on insert. |

**Deviation from `Entity` to note during review**: the base class generates its own `Id`.
`EmployeeIdentity` keys on `EmployeeId` instead, so the inherited `Id` is mapped to the same
column rather than adding a second key. The alternative — giving it an independent `Id` plus a
unique index on `EmployeeId` — enforces the same rule with an extra column and an extra index,
and loses the structural guarantee. The shared key is the reason FR-040 needs no handler check.

**No creator column.** Who established or removed the association is recorded in the audit
trail by the existing `AuditBehavior` (FR-048), per Principle XII and Confirmed Decision 6.

### Indexes

| Index | Columns | Unique | Purpose |
|---|---|---|---|
| `PK_EmployeeIdentities` | `EmployeeId` | yes | Primary key; enforces one association per employee. |
| `IX_EmployeeIdentities_TenantId_UserId` | `TenantId`, `UserId` | yes | Enforces one employee per user within a tenant (FR-041), and serves the sign-in lookup. |

### Rules

- **R1** — Linking an employee that already has an association is refused as `Conflict`
  (FR-046).
- **R2** — Linking a user identifier already associated with another employee in the same
  tenant is refused as `Conflict` (FR-046).
- **R3** — Removing an association deletes the association row and leaves the employee record
  untouched (FR-047). This is the one hard delete introduced by this feature, and it is
  permitted: an association is non-regulated administrative bookkeeping with no dependents,
  which is exactly the case Principle XII allows.
- **R4** — Resolving the caller's employee returns nothing when no association exists, and
  that is a normal outcome, not an error (FR-043, FR-044).
- **R5** — An employee and its association always share a tenant; cross-tenant linking fails
  as though the employee did not exist (FR-035, and User Story 5 scenario 5).

### Lifecycle

```text
(no association) --link--> Active --unlink--> (no association)
```

Deactivation is not used. An association is either present or removed; there is no meaningful
"inactive but retained" state, and retaining one would let a departed employee's account keep
resolving to a personnel record.

---

## 2. Tenant column across the model

### Marker

```text
Domain/Common/ITenantScoped   →   Guid TenantId { get; }
```

Applied to 46 entities. `OnModelCreating` walks the model, and every entity type implementing
the marker receives the tenant column, the global query filter, and a tenant-leading key on
each of its unique indexes.

### Coverage

| Schema | Tenant-scoped | Global |
|---|---|---|
| `Organization` | Plant, Area, Department, ProductionLine, Shift, JobPosition, JobPositionLevel | — |
| `People` | Employee, EmployeeAssignment, Promotion, **EmployeeIdentity** | — |
| `Competency` | AwarenessAcknowledgement, AwarenessTopic, Certification, CertificationType, Course, CourseSession, CourseSessionAttendee, CourseSkill, EmployeeSkill, JobPositionRequirement, Skill, SkillCategory, SkillCoverageRequirement, SkillEvaluation, TrainingAgent | — |
| `Compliance` | ComplianceReport, ComplianceReportItem, LaborSkillCertificate, MedicalExamRecord, MixedCommission, MixedCommissionMember, OrganizationalEnvironmentEvaluation, PsychosocialAssessment, PsychosocialCampaign, PsychosocialControlMeasure, SevereTraumaticEventRecord, TrainingPlan, TrainingPlanItem | **ThematicArea**, **SpecificOccupation** |
| `Risk` | JobPositionRiskAssessment, RiskImpactLevel, RiskProbabilityLevel, RiskThreshold | — |
| `Evidence` | Document, DocumentType, **AuditEntry** | — |

**Totals**: 46 tenant-scoped (45 existing + `EmployeeIdentity`), 2 global.

**Why `ThematicArea` and `SpecificOccupation` are global** (FR-027): their text is fixed by
STPS and appears verbatim on the DC-3 constancia. They are national instruments, identical for
every organization. Per-tenant copies would let one tenant's wording drift from the official
text, which invalidates the legal document — and a correction would have to be applied
separately to every tenant. They are readable by all and writable by none through the API.

**Why `AuditEntry` is tenant-scoped** (FR-036): an audit trail that mixes organizations cannot
be produced for one organization's inspection. It gains `TenantId` while remaining exempt from
the entity base contract as Principle XII provides — it stays append-only, with no active
state and no concurrency token.

### Query filter

Applied centrally to every marked entity:

> pass when the tenant is unresolved; otherwise the row's tenant must equal the resolved
> tenant.

The unresolved branch is what serves a global administrator operating across tenants (FR-030)
and what lets design-time model building proceed with no HTTP context.

### Write stamping

`TenantId` is applied by the persistence layer on insert, from `ITenantContext`, in the same
place `CreatedOn` is stamped. Handlers never set it and a client-supplied value is ignored
(FR-029).

### Unique index re-keying

All 33 existing unique indexes gain `TenantId` as their leading column, except those on the
two global catalogs (FR-033). A representative case:

| Index | Before | After |
|---|---|---|
| `IX_Plants_Code` | `Code` | `TenantId`, `Code` |

**Migration risk to check before applying**: existing rows all belong to one initial tenant,
so no re-keyed index can newly conflict. The audit is still scheduled in the quickstart
because a re-key that silently drops and recreates an index on a populated table is worth
confirming rather than assuming.

---

## 3. Abstractions

### `ICurrentUser` — changed

| Member | Change | Source |
|---|---|---|
| `UserId` | unchanged | `sub` claim |
| `DisplayName` | unchanged | `name` claim (FR-051) |
| `Email` | **added** | `email` claim |
| `TenantId` | **added** | resolved tenant |
| `IsGlobalAdministrator` | **added** | `super_admin` claim |
| `Scopes` | unchanged in shape | `scope` claim, split on spaces |
| `IsAuthenticated` | unchanged | — |
| `Department` | **removed** | now read from the associated employee (FR-052) |
| `EmployeeId` | **removed** | now resolved through `EmployeeIdentity` (FR-043) |

`Department` and `EmployeeId` leave the abstraction because neither is a property of the
caller's identity any more — both are properties of a personnel record that may not exist.
Keeping them would mean either a database read on every request or a value that is silently
empty, and the second is how a self-service check quietly stops narrowing.

### `ITenantContext` — new

| Member | Type | Meaning |
|---|---|---|
| `TenantId` | `Guid` | The resolved tenant. Meaningful only when resolved. |
| `IsResolved` | `bool` | Whether a tenant was resolved for this request. |

Declared in `Application/Common/Abstractions` beside `ICurrentUser`; implemented in `Api`;
consumed by `Persistence`. Dependencies point inward.

---

## 4. Not persisted

- **Users, roles, permissions, tenants.** Owned by Gatekeeper (FR-037). `TenantId` is a bare
  `Guid` reference with no foreign key and no local tenant table — SkillMatrix has nothing to
  point a constraint at, and creating a tenant table to satisfy one would be the second source
  of truth Principle X exists to prevent.
- **Capabilities.** Constants in `Capabilities.cs`, projected into the catalog endpoint. Never
  a table.
- **Sessions and tokens.** Held by the browser; the API is stateless.

---

## 5. Migration

One migration covers all of it: add `TenantId` to 46 tables, create `EmployeeIdentities`,
re-key 33 unique indexes, backfill existing rows to the initial tenant.

Per Principle VIII this plan neither creates nor applies it. The commands are in
[quickstart.md](quickstart.md) for the maintainer to run.
