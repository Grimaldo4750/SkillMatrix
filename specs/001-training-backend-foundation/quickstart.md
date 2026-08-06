# Quickstart: Training Backend Foundation

How to run and validate this feature end to end. Implementation detail belongs in `tasks.md`;
this document is the run-and-verify guide.

## Prerequisites

- .NET 10 SDK
- Microsoft SQL Server reachable from the development machine (LocalDB, Developer Edition, or a
  shared instance)
- A writable directory for evidence binaries — a local path or a UNC share

## 1. Configure

Two configuration values are required and neither may be committed. Use user secrets in
development.

```bash
dotnet user-secrets set "ConnectionStrings:SkillMatrix" "Server=(localdb)\\MSSQLLocalDB;Database=SkillMatrix;Trusted_Connection=True;TrustServerCertificate=True" --project backend/src/SkillMatrix.Api
```

```bash
dotnet user-secrets set "FileStorage:RootPath" "C:\\SkillMatrixEvidence" --project backend/src/SkillMatrix.Api
```

The simulated identity section is also set through user secrets. Its shape and its startup
rules are in [contracts/identity.md](./contracts/identity.md). The application refuses to start
if the section is enabled while the environment is Production.

## 2. Create the database — maintainer only

**Principle VIII: no agent and no automated tooling may create or apply a migration.** The two
commands below are for the maintainer to run by hand after reviewing the model.

```powershell
dotnet ef migrations add InitialTrainingBackendFoundation --project backend/src/SkillMatrix.Persistence --startup-project backend/src/SkillMatrix.Api --output-dir Providers/SqlServer/Migrations
```

```powershell
dotnet ef database update --project backend/src/SkillMatrix.Persistence --startup-project backend/src/SkillMatrix.Api
```

The migration creates the six schemas — `Organization`, `People`, `Competency`, `Compliance`,
`Risk`, `Evidence` — and seeds the five-level risk probability, impact, and threshold scales via
`HasData`, with fixed identifiers so the seed compares stable across future migrations.

The official STPS thematic-area and specific-occupation catalogs are **not** seeded by this
migration and remain empty tables: their content is fixed by an STPS instrument this feature
does not have access to, and inventing it would put fabricated legal text into a database that
produces real compliance documents. See
`backend/src/SkillMatrix.Persistence/Seed/OfficialCatalogs/README.md` for the file format the
maintainer populates once the official content is available, and `spec.md`'s **Dependencies**
section for the standing dependency this represents.

## 3. Build and run

```bash
dotnet build backend/SkillMatrix.sln
```

```bash
dotnet run --project backend/src/SkillMatrix.Api
```

The generated OpenAPI document is served at `/openapi/v1.json`.

## 4. Run the unit tests

```bash
dotnet test backend/SkillMatrix.sln
```

Covers Application handlers and FluentValidation validators. No database is involved.

## 5. Validate the feature

Request files live beside the solution at `backend/http/` — one per catalog group, plus
`identity.http`. Each file declares the simulated tokens at the top so the role switch is a
one-line edit. Run them top to bottom in the order below.

### 5.1 Identity — proves User Story 6

1. `GET /api/v1/me` with no token → `Unauthenticated` (401).
2. `GET /api/v1/me` with an unknown token → `Unauthenticated` (401).
3. `GET /api/v1/me` with each of the five tokens → `Success`, each returning its own
   `userId`, mocked `displayName` and `department`, and the scope set of its role.
4. `POST /api/v1/plants` with the Employee token → `Forbidden` (403).

### 5.2 Organization — proves User Story 1

1. Create a plant, then an area, department, production line, and two shifts under it.
2. Create an area referencing a non-existent plant → `ValidationFailed` (400) naming `plantId`.
3. Create a job position, then levels A, B, and C with ordinals 1, 2, 3. Repeat ordinal 2 →
   `Conflict` (409).
4. `POST /production-lines/{id}/deactivate` without a reason → `ValidationFailed` (400).
5. `POST /departments/{id}/deactivate` while it has an active line → `BusinessRuleViolation`
   (422) with `blockingReferences` naming `ProductionLine`.
6. Deactivate the line with a reason → `Success`; the record is still returned by
   `GET /production-lines/{id}` with `isActive: false`.
7. `DELETE /plants/{id}` → `BusinessRuleViolation` (422),
   `error.catalog.regulatedRecordCannotBeHardDeleted`; `DELETE /areas/{id}` on an area nothing
   references → `NoContent` (204), and the audit trail retains the `HardDeleted` entry.
8. `PUT /areas/{id}` with a stale `rowVersion` → `Conflict` (409).

### 5.3 People — proves User Story 2

1. Create an employee. `GET /employees/{id}/assignments` returns one open assignment.
2. Create a second employee with the same employee number in the same plant → `Conflict` (409).
3. Create with a malformed CURP → `ValidationFailed` (400) naming `curp`.
4. Update the employee's `jobPositionLevelId`. The assignment history now has two rows: the
   first closed with an end date, the second open.
5. `GET /plants/{id}/obligations` before and after crossing 50 active employees; the obligation
   set changes from `Intermediate` to `Full` and `mixedCommissionRequired` becomes true.
6. `POST /employees/{id}/terminate` → the employee is inactive, the assignment is closed, and
   the record remains readable.

### 5.4 Competency — proves User Story 3

1. Create a skill category, then a skill with `isCritical: true` and no coverage requirement →
   `ValidationFailed` (400).
2. Create the same skill with one coverage requirement → `Created` (201).
3. Create a skill with `expires: true` and `validityMonths: 0` → `ValidationFailed` (400).
4. Create a course without `durationHours` → `ValidationFailed` (400); repeat without
   `thematicAreaId` and without `specificOccupationId` → same, each naming its field.
5. Link the course to the skill at `Unassisted`; repeat the same skill → `Conflict` (409).
6. Create an external training agent without `stpsRegistrationNumber` → `ValidationFailed`
   (400); create an internal one without those fields → `Created` (201).
7. Add a requirement to job position level B, then add the same skill again → `Conflict` (409).

### 5.5 STPS compliance — proves User Story 4

1. `GET /thematic-areas` → each row carries the official Spanish text and an English label.
2. `PUT /thematic-areas/{id}` sending `officialName` → `Forbidden` (403),
   `error.officialCatalog.officialFieldsAreImmutable`.
3. `PUT /thematic-areas/{id}` sending only `englishLabel` → `Success`.
4. Create a mixed commission for the plant, add three employer and two worker members, then
   `POST /mixed-commissions/{id}/activate-commission` → `BusinessRuleViolation` (422),
   `error.mixedCommission.representationNotBalanced`.
5. Balance the members but omit a secretary → `BusinessRuleViolation` (422),
   `error.mixedCommission.presidentAndSecretaryRequired`.
6. Fix both → `Success`, status becomes `Active`.

### 5.6 Risk configuration — proves User Story 5

1. Seeded scales return five probability and five impact levels, valued 1 through 5.
2. `PUT /risk-probability-levels/{id}` changing `name` and `colorToken` → `Success`; the same
   call attempting to change `value` leaves it unchanged, because `value` is immutable and is
   not part of the request contract. No create and no delete operation exists on either scale.
3. `PUT /risk-thresholds` with a set that skips score 13 → `ValidationFailed` (400),
   `error.riskThreshold.uncoveredScoreRange`.
4. `PUT /risk-thresholds` with ranges overlapping on 9–11 → `ValidationFailed` (400),
   `error.riskThreshold.overlappingScoreRange`.
5. A complete set → `Success`; probability 4 × impact 5 resolves to exactly one named level.

### 5.7 Audit trail — proves the compliance backbone

After running the steps above, query the audit table directly:

```sql
SELECT TOP 50 EntityType, EntityId, Action, ActingUserId, ActingUserDisplayName,
              OccurredOn, Reason
FROM Evidence.AuditEntries
ORDER BY OccurredOn DESC;
```

Expected: one row per mutating call, every row carrying an actor and an instant; `Reason`
populated on every `Deactivated` and `Activated` row and null elsewhere; `BeforeState` null only
on `Created`; `AfterState` null only on `HardDeleted`. No entity table contains a `CreatedBy`,
`ModifiedBy`, `ModifiedOn`, or `DeactivatedBy` column.

## Expected outcome

All six user stories demonstrated, the audit trail complete for every mutation performed, and
no hard-deleted regulated record anywhere in the run.
