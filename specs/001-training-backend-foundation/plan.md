# Implementation Plan: Training Backend Foundation

**Branch**: `001-training-backend-foundation` | **Date**: 2026-07-28 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-training-backend-foundation/spec.md`

## Summary

Stand up the SkillMatrix backend from an empty repository: a four-project Clean Architecture
solution on .NET 10, the complete 47-entity domain model for manufacturing training and
Mexican labour-law compliance, and working CRUD endpoints for the five catalog groups
(organization, people, competency, STPS compliance, risk configuration). Entities that record
a process are modelled and mapped but receive no endpoints in this feature.

The technical approach is deliberately conventional: CQRS vertical slices dispatched through
the source-generated `Mediator`, validation and audit as pipeline behaviors so no handler
repeats them, repositories confined to data access, and a single generic catalog pattern
repeated across every catalog resource so that adding the sixth catalog costs the same as the
first. Two cross-cutting mechanisms carry most of the compliance weight: the audit-trail
behavior that writes one JSON-snapshot row per mutating operation, and the entity base
contract that gives every entity exactly an active flag, a row version, and a creation
instant — and nothing else.

Authentication is a deliberate, time-boxed scaffold: statically configured bearer tokens
mapped to five scope bundles, with the profile mocked. It is recorded in Complexity Tracking
and its removal is a precondition of the identity-provider specification.

## Technical Context

**Language/Version**: C# 14 on .NET 10 (fixed by the constitution, *Backend Standards*)

**Primary Dependencies**: `Mediator` (source-generated dispatch), `Mapster` (mapping),
`Serilog` (structured logging), `Entity Framework Core` 10 (ORM), `FluentValidation`
(validation), `Asp.Versioning` (API versioning). All mandated by Principle IX. `MediatR` and
`AutoMapper` are forbidden. Test-only additions approved by the maintainer on 2026-07-28:
`xUnit v3` (Apache-2.0), `NSubstitute` (BSD-3-Clause), `Shouldly` (BSD-3-Clause).
`FluentAssertions` is deliberately excluded because its v8 licence is commercial, and `Moq` is
deliberately excluded over its telemetry incident. API documentation uses the OpenAPI support
built into .NET 10; no third-party documentation UI is added.

**Storage**: Microsoft SQL Server, code-first. Database `SkillMatrix`, with one schema per
subdomain — `Organization`, `People`, `Competency`, `Compliance`, `Risk`, `Evidence`. Every
object is schema-qualified per Principle VIII. All provider-specific concerns live under
`SkillMatrix.Persistence/Providers/SqlServer/`. Evidence binaries are written through an
`IFileStorage` abstraction whose only implementation targets a configurable local disk or UNC
path.

**Testing**: Unit tests over Application handlers and FluentValidation validators, with no
database. Requested by the maintainer on 2026-07-28. Integration and endpoint tests are not
part of this feature.

**Target Platform**: Windows Server, ASP.NET Core hosted behind IIS. Evidence binaries on a
local disk or UNC path reachable from the application pool identity.

**Project Type**: Backend only. The React frontend is a separate future specification.

**Performance Goals**: Any catalog list returns its first page of 50 records within one
second at a data volume of 5,000 employees, 500 skills, and 300 courses (SC-004).

**Constraints**: No migration may be created or applied by tooling — Principle VIII makes that
a maintainer-only manual operation. No identity store may be persisted — Principle X. No
audit columns on entities — Principle XII. All instants stored and returned in UTC with no
backend conversion. Reasons never travel in a URL.

**Scale/Scope**: 47 entities; 25 catalog resources with 7 operations each; 5,000 employees,
500 skills, 300 courses, and a plant count in the low single digits.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Pillar gate — BLOCKING, evaluate first**

- [x] **Never Assume** — PASS. Every field above holds a value either fixed by the constitution
      or confirmed by the maintainer. Three question rounds were put during planning (12
      questions on 2026-07-28) and all were answered before this plan was written. Three of the
      answers were constitutional amendments and were applied first, taking the constitution to
      v4.0.0. No placeholder, no default chosen on the maintainer's behalf, and no
      `[NEEDS CLARIFICATION]` marker appears in this plan or its artifacts.

**Backend gates**

- [x] **Layering** — PASS. Four projects; `Domain` references nothing, `Application` references
      `Domain`, `Persistence` references `Domain` and `Application`, `Api` references
      `Application` and `Persistence` for dependency-injection registration only.
- [x] **Feature slices** — PASS. Every use case is placed at
      `Application/Features/[Feature]/[UseCase]{Command|Query,Handler,Validation}.cs`. The
      catalog use cases follow one uniform shape across all 25 resources.
- [x] **Logic placement** — PASS. Dependency checks, uniqueness rules, activation rules, and
      hard-delete eligibility live in handlers. Repositories expose only retrieve, add, update,
      remove, exists, count, and paginate. No `IQueryable` crosses the Persistence boundary;
      paged queries return materialized result objects.
- [x] **One public type per file** — PASS. Enforced by convention across generated code.
- [x] **Thin controllers** — PASS. Controllers bind route parameters and Api-layer request
      contracts, build the command or query, dispatch it, and map the envelope to a status code.
- [x] **Response envelope** — PASS. Every response is wrapped; `ResponseCode` values are used
      exactly as the constitution numbers them; messages are translation keys; the status map is
      applied in one place in middleware.
- [x] **Provider isolation** — PASS. The SQL Server package, connection-string construction,
      the row-version mapping, and JSON column configuration are confined to
      `Persistence/Providers/SqlServer/`.
- [x] **Migration safety** — PASS. This plan creates no migration. The commands the maintainer
      must run manually are listed in [quickstart.md](./quickstart.md).
- [x] **Approved stack** — PASS. The six mandated libraries and nothing else in production
      code. The three test libraries were approved with their licences stated.
- [x] **Versioning** — PASS. All routes under `/api/v1/`. Nothing is published yet, so no
      breaking-change question arises. All access to the caller goes through `ICurrentUser`.

**Frontend gates** — N/A. This feature is backend-only.

**Cross-cutting gates**

- [x] **Auditability** — PASS. Every mutating operation writes one audit row through a pipeline
      behavior; regulated records are append-only with supersede semantics; hard delete is
      blocked on every regulated entity; the certification evidentiary chain is complete in the
      data model. No regulatory requirement was inferred — all sixteen regulatory questions
      were answered by the maintainer and are recorded in the spec's Confirmed Decisions table.
- [x] **Comment hygiene** — PASS. XML summaries on public types and members; no reference to
      agents, prompts, specs, branches, or task identifiers anywhere in code or comments.

**Post-Phase 1 re-check**: re-evaluated after the data model and contracts were written. All
gates still pass. The single recorded deviation is unchanged and is tracked below.

## Project Structure

### Documentation (this feature)

```text
specs/001-training-backend-foundation/
├── plan.md              # This file
├── spec.md              # Feature specification
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
│   ├── README.md
│   ├── envelope.md
│   ├── identity.md
│   ├── catalog-operations.md
│   └── catalog-resources.md
└── checklists/
    └── requirements.md
```

### Source Code (repository root)

```text
backend/
├── SkillMatrix.sln
├── src/
│   ├── SkillMatrix.Domain/
│   │   ├── Common/                  # Entity base contract, audit action enum
│   │   ├── Entities/
│   │   │   ├── Organization/        # Plant, Area, Department, ProductionLine, Shift,
│   │   │   │                        # JobPosition, JobPositionLevel
│   │   │   ├── People/              # Employee, EmployeeAssignment, Promotion
│   │   │   ├── Competency/          # SkillCategory, Skill, SkillCoverageRequirement,
│   │   │   │                        # JobPositionRequirement, Course, CourseSkill,
│   │   │   │                        # TrainingAgent, CertificationType, AwarenessTopic,
│   │   │   │                        # CourseSession, CourseSessionAttendee, EmployeeSkill,
│   │   │   │                        # SkillEvaluation, Certification,
│   │   │   │                        # AwarenessAcknowledgement
│   │   │   ├── Compliance/          # ThematicArea, SpecificOccupation, MixedCommission,
│   │   │   │                        # MixedCommissionMember, TrainingPlan, TrainingPlanItem,
│   │   │   │                        # LaborSkillCertificate, ComplianceReport,
│   │   │   │                        # ComplianceReportItem, PsychosocialCampaign,
│   │   │   │                        # PsychosocialAssessment,
│   │   │   │                        # OrganizationalEnvironmentEvaluation,
│   │   │   │                        # PsychosocialControlMeasure, SevereTraumaticEventRecord,
│   │   │   │                        # MedicalExamRecord
│   │   │   ├── Risk/                # RiskProbabilityLevel, RiskImpactLevel, RiskThreshold,
│   │   │   │                        # JobPositionRiskAssessment
│   │   │   └── Evidence/            # DocumentType, Document, AuditEntry
│   │   ├── Enums/                   # ProficiencyLevel, AuditAction, TrainingAgentKind, ...
│   │   ├── ValueObjects/            # Curp, Rfc, SocialSecurityNumber
│   │   ├── Exceptions/
│   │   └── Repositories/            # One interface per aggregate
│   ├── SkillMatrix.Application/
│   │   ├── Common/
│   │   │   ├── Abstractions/        # ICurrentUser, IFileStorage, IUnitOfWork, IClock
│   │   │   ├── Behaviors/           # Validation, Logging, Audit, Transaction
│   │   │   ├── Mapping/             # Mapster configuration
│   │   │   └── Responses/           # Envelope, ResponseCode, paged result
│   │   └── Features/
│   │       ├── Plants/              # CreatePlantCommand/Handler/Validation, ...
│   │       ├── Areas/
│   │       ├── Departments/
│   │       ├── ProductionLines/
│   │       ├── Shifts/
│   │       ├── JobPositions/
│   │       ├── JobPositionLevels/
│   │       ├── JobPositionRequirements/
│   │       ├── Employees/
│   │       ├── SkillCategories/
│   │       ├── Skills/
│   │       ├── SkillCoverageRequirements/
│   │       ├── Courses/
│   │       ├── CourseSkills/
│   │       ├── CertificationTypes/
│   │       ├── TrainingAgents/
│   │       ├── AwarenessTopics/
│   │       ├── ThematicAreas/
│   │       ├── SpecificOccupations/
│   │       ├── DocumentTypes/
│   │       ├── MixedCommissions/
│   │       ├── MixedCommissionMembers/
│   │       ├── RiskProbabilityLevels/
│   │       ├── RiskImpactLevels/
│   │       ├── RiskThresholds/
│   │       └── Identity/             # GetCurrentUserQuery
│   ├── SkillMatrix.Persistence/
│   │   ├── Configurations/           # One IEntityTypeConfiguration per entity
│   │   ├── Providers/
│   │   │   └── SqlServer/            # Provider package, options, row version, JSON columns,
│   │   │                             # Migrations/ (created manually by the maintainer)
│   │   ├── Repositories/
│   │   ├── Seed/                     # STPS official catalogs, risk scales
│   │   ├── Storage/                  # FileSystemFileStorage
│   │   └── SkillMatrixDbContext.cs
│   └── SkillMatrix.Api/
│       ├── Controllers/V1/           # One controller per catalog resource
│       ├── Contracts/                # Api-layer request and response DTOs
│       ├── Authentication/           # Simulated token handler, scope policies
│       ├── Middleware/               # Exception-to-envelope translation
│       └── Program.cs
└── tests/
    └── SkillMatrix.Application.UnitTests/
        ├── Behaviors/
        ├── Features/
        └── Validators/
```

Solution folders group the projects as `Domain`, `Application`, `Persistence`, `Api`, and
`Tests`, as *Backend Standards* requires.

**Structure Decision**: The layout above is the one mandated by the constitution's *Backend
Standards*, expanded in two ways this feature requires. First, `Domain/Entities/` is
subdivided by subdomain so that the folder structure mirrors the six database schemas — with
47 entities a flat folder would be unreadable, and the mapping from folder to schema removes a
class of configuration mistakes. Second, `Persistence/Seed/` and `Persistence/Storage/` are
added for the official STPS catalog seed data and the file-storage implementation, both of
which are Persistence concerns with no home in the base layout. No project is added beyond the
four mandated plus one test project.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Simulated bearer tokens in configuration, with mocked display name and department (`Api/Authentication/`) | No identity provider exists yet, but endpoints must declare and enforce authorization now, and every audit row needs an actor. The maintainer directed this scaffold on 2026-07-28 and Principle X was amended to permit it with an explicit sunset. | Leaving endpoints unauthenticated was rejected because the audit trail would have no actor and the authorization model would go unexercised until the identity provider arrives. Building a real user store was rejected because Principle X forbids persisting identity and it would have to be migrated away. **Sunset condition**: removed in full by the identity-provider specification; the configuration section is excluded from version control and the application refuses to start with it enabled in production. |
