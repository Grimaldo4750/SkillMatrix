# Phase 1 Data Model: Training Backend Foundation

**Date**: 2026-07-28 | **Plan**: [plan.md](./plan.md) | **Spec**: [spec.md](./spec.md)

Database `SkillMatrix`. Six schemas. Entity classes singular, tables plural, PascalCase
throughout. 47 entities. Entities marked **Catalog** receive endpoints in this feature;
entities marked **Process** are mapped and configured but have no endpoints until the process
specifications.

---

## Entity base contract

Every entity carries exactly these three infrastructural columns and no others. Audit columns
are forbidden by Principle XII.

| Column | Type | Notes |
|---|---|---|
| `Id` | `Guid` | UUIDv7, generated in the handler before persistence |
| `IsActive` | `bool` | Soft-delete state; defaults to true |
| `RowVersion` | `byte[]` | SQL Server row version, mapped as concurrency token |
| `CreatedOn` | `DateTimeOffset` | UTC instant; intrinsic data, not audit |

`AuditEntry` is the sole exception: it is append-only, carries no `IsActive` and no
`RowVersion`, and is never the target of an update.

Common conventions applied to every entity below:

- `Code` columns are unique within the scope stated, case-insensitive, trimmed, max 32 chars.
- `Name` max 200 chars, `Description` max 1000 chars, both stored in English (Principle
  *Language of persisted data*), except the official STPS catalogs.
- Every foreign key is required unless the column is listed as optional.
- Deactivation requires a reason; the reason is written to `AuditEntry`, never to the entity.

---

## Schema `Organization`

### Plant *(Catalog)*

| Field | Type | Rules |
|---|---|---|
| `Code` | string | Unique across all plants |
| `Name` | string | Required |
| `LegalName` | string | Required; the registered company name |
| `Rfc` | `Rfc` value object | Required; 12-character legal-entity pattern |
| `Address` | string | Required, max 500 |
| `TimeZoneId` | string | Required; IANA identifier used by the presentation layer |

Derived, not stored: `ActiveHeadcount` (count of active employees whose current assignment
resolves to this plant) and `ApplicableObligations` (see FR-019 thresholds: 15 or fewer, 16 to
50, above 50).

### Area *(Catalog)*

`PlantId`, `Code` (unique within plant), `Name`, `Description` (optional).

### Department *(Catalog)*

`AreaId`, `Code` (unique within area), `Name`, `Description` (optional).

### ProductionLine *(Catalog)*

`DepartmentId`, `Code` (unique within department), `Name`, `Description` (optional). The unit at
which critical-skill coverage is measured.

### Shift *(Catalog)*

`PlantId`, `Code` (unique within plant), `Name`, `StartTime` (`TimeOnly`), `EndTime`
(`TimeOnly`), `CrossesMidnight` (`bool`, derived on write from the two times and stored so
queries need not recompute it).

### JobPosition *(Catalog)*

`DepartmentId`, `Code` (unique within department), `Name`, `Description` (optional).

### JobPositionLevel *(Catalog)*

`JobPositionId`, `Code` (unique within job position), `Name`, `Ordinal` (`int`, unique within
job position, greater than zero). Ordinal establishes progression order; the next level is the
one with the next-highest ordinal in the same job position.

**Relationships**: Plant 1—* Area 1—* Department 1—* ProductionLine. Department 1—*
JobPosition 1—* JobPositionLevel. Plant 1—* Shift.

---

## Schema `People`

### Employee *(Catalog)*

| Field | Type | Rules |
|---|---|---|
| `EmployeeNumber` | string | Unique within plant, resolved through the current assignment |
| `FirstName` | string | Required |
| `PaternalSurname` | string | Required |
| `MaternalSurname` | string | Optional |
| `Curp` | `Curp` value object | Required, unique system-wide, 18-character official pattern |
| `Rfc` | `Rfc` value object | Required, 13-character natural-person pattern |
| `SocialSecurityNumber` | `SocialSecurityNumber` value object | Required, 11 digits |
| `BirthDate` | `DateOnly` | Required, must be in the past |
| `HireDate` | `DateOnly` | Required, not before birth date plus 15 years |
| `TerminationDate` | `DateOnly` | Optional; set on termination, must not precede hire date |
| `CorporateEmail` | string | Optional, valid mail address, unique when present |

Regulated entity: hard delete is rejected unconditionally.

### EmployeeAssignment *(Process)*

`EmployeeId`, `JobPositionLevelId`, `ProductionLineId`, `ShiftId`, `EffectiveFrom`
(`DateOnly`), `EffectiveTo` (`DateOnly`, null while current), `ChangeReason`.

**Invariants**: exactly one assignment per employee has a null `EffectiveTo`; assignment
periods for one employee never overlap; an assignment is never edited in place — a change
closes the current row and opens a new one.

### Promotion *(Process)*

`EmployeeId`, `FromJobPositionLevelId` (optional for a first placement),
`ToJobPositionLevelId`, `EffectiveDate`, `Justification`, `ApprovedByEmployeeId`,
`RequirementEvaluationSnapshot` (JSON capture of the target level's requirement profile and the
employee's proficiency against it at the moment of approval).

**Invariant**: the target level must belong to the same job position as the source level and
carry a higher ordinal, unless the promotion is explicitly recorded as a cross-position move.

---

## Schema `Competency`

### SkillCategory *(Catalog)*

`Code` (unique), `Name`, `Description` (optional).

### Skill *(Catalog)*

| Field | Type | Rules |
|---|---|---|
| `SkillCategoryId` | Guid | Required |
| `Code` | string | Unique across all skills |
| `Name` | string | Required |
| `Description` | string | Optional |
| `IsCritical` | bool | When true, at least one `SkillCoverageRequirement` must exist |
| `Expires` | bool | |
| `ValidityMonths` | int? | Required and greater than zero when `Expires` is true; null otherwise |
| `RequiresCertification` | bool | |

### SkillCoverageRequirement *(Catalog)*

`SkillId`, `ProductionLineId`, `ShiftId`, `MinimumProficiency` (`ProficiencyLevel`),
`MinimumQualifiedHeadcount` (`int`, greater than zero). Unique on the triple skill + line +
shift.

### JobPositionRequirement *(Catalog)*

`JobPositionLevelId`, `SkillId`, `MinimumProficiency` (`ProficiencyLevel`), `IsMandatory`
(`bool`). Unique on job position level + skill.

### Course *(Catalog)*

| Field | Type | Rules |
|---|---|---|
| `Code` | string | Unique across all courses |
| `Name` | string | Required |
| `Description` | string | Optional |
| `DurationHours` | int | Required, greater than zero — mandatory on the DC-3 |
| `Modality` | `CourseModality` enum | `Classroom`, `OnTheJob`, `Online`, `Mixed` |
| `ThematicAreaId` | Guid | Required — mandatory on the DC-3 |
| `SpecificOccupationId` | Guid | Required — mandatory on the DC-3 |
| `IsLegallyMandatory` | bool | |
| `ValidityMonths` | int? | Greater than zero when present |

### CourseSkill *(Catalog)*

`CourseId`, `SkillId`, `GrantedProficiency` (`ProficiencyLevel`). Unique on course + skill.

### TrainingAgent *(Catalog)*

| Field | Type | Rules |
|---|---|---|
| `Kind` | `TrainingAgentKind` enum | `Internal`, `External` |
| `EmployeeId` | Guid? | Required when `Internal`, forbidden when `External` |
| `LegalName` | string? | Required when `External` |
| `Rfc` | `Rfc`? | Required when `External` |
| `StpsRegistrationNumber` | string? | Required when `External` — the DC-5 registration |
| `RegistrationValidUntil` | `DateOnly`? | Required when `External` |

**Rule**: an external agent whose registration has lapsed remains readable and remains linked to
historical constancias, but is rejected as the agent of a new course session.

### CertificationType *(Catalog)*

`Code` (unique), `Name`, `IssuerCategory` (`Internal`, `Conocer`, `ExternalBody`),
`ValidityMonths` (`int?`, greater than zero when present), `RequiresDocument` (`bool`).

### AwarenessTopic *(Catalog)*

`Code` (unique), `Name`, `Description`, `AppliesToAllEmployees` (`bool`),
`RequiredForJobPositionIds` (join to JobPosition when not applying to all).

### CourseSession *(Process)*

`CourseId`, `TrainingAgentId`, `InstructorEmployeeId` (optional when the agent is external),
`StartDate`, `EndDate`, `Location`, `Status` (`Planned`, `InProgress`, `Completed`,
`Cancelled`).

**State transitions**: `Planned` → `InProgress` → `Completed`; `Planned` or `InProgress` →
`Cancelled`. `Completed` is terminal and is the only state from which constancias may be
issued.

### CourseSessionAttendee *(Process)*

`CourseSessionId`, `EmployeeId`, `Attended` (`bool`), `Score` (`decimal?`), `Passed` (`bool?`).
Unique on session + employee.

### EmployeeSkill *(Process)*

`EmployeeId`, `SkillId`, `CurrentProficiency`, `AchievedOn` (`DateOnly`), `ExpiresOn`
(`DateOnly?`, computed from the skill's validity at the moment of achievement and never
recalculated afterwards), `LastEvaluatedByEmployeeId`, `Status` (`Valid`, `ExpiringSoon`,
`Expired`, `Revoked`). Unique on employee + skill. Regulated entity.

### SkillEvaluation *(Process)*

`EmployeeId`, `SkillId`, `ProficiencyBefore` (nullable for a first evaluation),
`ProficiencyAfter`, `EvaluationDate`, `EvaluatorEmployeeId`, `Method` (`Observation`,
`Examination`, `OnTheJobTraining`, `CoursePass`, `ExternalCertification`), `Outcome`
(`Achieved`, `NotAchieved`), `Comments`, `DocumentId` (optional),
`SupersedesEvaluationId` (optional), `CorrectionReason` (required when superseding).
Append-only. Regulated entity.

### Certification *(Process)*

`EmployeeId`, `CertificationTypeId`, `FolioNumber`, `IssuedOn`, `ExpiresOn` (computed from the
type's validity), `IssuingTrainingAgentId` (optional), `IssuingBodyName` (optional, for an
external body that is not a registered agent), `Status` (`Valid`, `Expired`, `Revoked`,
`Superseded`), `DocumentId` (required when the type requires a document),
`SupersedesCertificationId` (optional, set on renewal). Regulated entity.

### AwarenessAcknowledgement *(Process)*

`AwarenessTopicId`, `EmployeeId`, `AcknowledgedOn`, `DocumentId` (optional). Unique on topic +
employee + acknowledgement date.

---

## Schema `Compliance`

### ThematicArea *(Catalog, official)*

`OfficialCode` (unique, immutable), `OfficialName` (Spanish verbatim, immutable),
`EnglishLabel` (editable). Writes to the two official fields are rejected with `Forbidden`.

### SpecificOccupation *(Catalog, official)*

`OfficialCode` (unique, immutable), `OfficialName` (Spanish verbatim, immutable),
`EnglishLabel` (editable). Same rule.

### MixedCommission *(Catalog)*

`PlantId`, `EstablishedOn` (`DateOnly`), `RegistrationIdentifier` (optional),
`ValidFrom`, `ValidTo`, `Status` (`Draft`, `Active`, `Expired`, `Dissolved`),
`IsLegallyRequired` (`bool`, derived on creation from the plant's active headcount and stored,
because the obligation is judged at the moment of constitution). Regulated entity.

**Activation rule**: the transition `Draft` → `Active` is rejected unless the count of employer
representatives equals the count of worker representatives, and there is exactly one
`President` and exactly one `Secretary` among the members.

### MixedCommissionMember *(Catalog)*

`MixedCommissionId`, `EmployeeId`, `RepresentedSide` (`Employer`, `Worker`), `Position`
(`President`, `Secretary`, `Member`), `MemberFrom`, `MemberTo` (optional). Unique on commission
+ employee over overlapping periods.

### TrainingPlan *(Process)*

`PlantId`, `MixedCommissionId`, `Name`, `PeriodStart`, `PeriodEnd`, `Status` (`Draft`,
`Approved`, `Submitted`, `Closed`), `SubmittedOn` (optional). **Invariant**: `PeriodEnd` minus
`PeriodStart` must not exceed two years, per the DC-2 rule. Regulated entity.

### TrainingPlanItem *(Process)*

`TrainingPlanId`, `CourseId`, `TargetJobPositionLevelId` (optional), `TargetDepartmentId`
(optional), `PlannedHeadcount`, `ScheduledFrom`, `ScheduledTo`. At least one of the two targets
must be present.

### LaborSkillCertificate *(Process)* — the DC-3 constancia

Legal snapshot; immutable once issued. A correction issues a new constancia that supersedes it.

| Field | Source |
|---|---|
| `EmployeeId`, `EmployeeFullNameSnapshot`, `EmployeeCurpSnapshot` | Employee at issuance |
| `PlantLegalNameSnapshot`, `PlantRfcSnapshot` | Plant at issuance |
| `CourseSessionId`, `CourseNameSnapshot`, `DurationHoursSnapshot` | Session and course |
| `PeriodFrom`, `PeriodTo` | Session execution period |
| `ThematicAreaCodeSnapshot`, `ThematicAreaNameSnapshot` | Official catalog |
| `SpecificOccupationCodeSnapshot`, `SpecificOccupationNameSnapshot` | Official catalog |
| `TrainingAgentId`, `TrainingAgentNameSnapshot`, `TrainingAgentRegistrationSnapshot` | Agent |
| `FolioNumber`, `IssuedOn` | Issuance |
| `InstructorEmployeeId`, `EmployerRepresentativeEmployeeId`, `WorkerRepresentativeEmployeeId` | The three signatories |
| `DocumentId` | The signed scan, when captured |
| `SupersedesCertificateId`, `CorrectionReason` | Correction chain |

Regulated entity. Hard delete rejected; update after issuance rejected.

### ComplianceReport *(Process)* — the DC-4

`PlantId`, `PeriodStart`, `PeriodEnd`, `Status` (`Draft`, `Submitted`), `SubmittedOn`,
`TotalCertificates`. Regulated entity.

### ComplianceReportItem *(Process)*

`ComplianceReportId`, `LaborSkillCertificateId`. Unique on the pair; a constancia appears in at
most one submitted report.

### PsychosocialCampaign *(Process)*

`PlantId`, `Instrument` (`GuideOne`, `GuideTwo`, `GuideThree`), `PeriodStart`, `PeriodEnd`,
`Status` (`Planned`, `InProgress`, `Analysed`, `Closed`), `Scope`. Regulated entity.

### PsychosocialAssessment *(Process)*

`PsychosocialCampaignId`, `EmployeeId`, `RiskLevel` (`Null`, `Low`, `Medium`, `High`,
`VeryHigh`), `RecordedOn`. **Confidential**: readable only by scopes explicitly granted for
psychosocial data; excluded from general employee reads.

### OrganizationalEnvironmentEvaluation *(Process)*

`PsychosocialCampaignId`, `Scope`, `Result`, `EvaluatedOn`. Required only for plants above 50
active employees.

### PsychosocialControlMeasure *(Process)*

`PsychosocialCampaignId`, `Description`, `ResponsibleEmployeeId`, `DueDate`, `Status`
(`Planned`, `InProgress`, `Completed`, `Cancelled`), `DocumentId` (optional).

### SevereTraumaticEventRecord *(Process)*

`EmployeeId`, `EventDate`, `ReportedOn`, `ReferralMade` (`bool`), `ReferralDetail`,
`FollowUpStatus`. **Confidential**.

### MedicalExamRecord *(Process)*

`EmployeeId`, `ExamType`, `PerformedOn`, `ResultSummary`, `DocumentId` (optional).
**Confidential**.

---

## Schema `Risk`

### RiskProbabilityLevel *(Catalog, seeded, fixed size)*

`Value` (`int`, 1–5, unique), `Name`, `Description`, `ColorToken`. Exactly five rows, seeded.
Only `Name`, `Description`, and `ColorToken` are editable; `Value` is immutable. No create, no
deactivate, no activate, no hard delete, so the 5×5 matrix can never be left incomplete.

### RiskImpactLevel *(Catalog, seeded, fixed size)*

`Value` (`int`, 1–5, unique), `Name`, `Description`, `ColorToken`. Same rules.

### RiskThreshold *(Catalog)*

`MinimumScore` (`int`), `MaximumScore` (`int`), `RiskLevelName`, `ColorToken`. **Set-level
invariant**: the union of ranges covers 1 through 25 with no gap and no overlap; a save that
breaks it is rejected with the offending range named.

### JobPositionRiskAssessment *(Process)*

`JobPositionLevelId`, `RiskProbabilityLevelId`, `RiskImpactLevelId`, `Score` (stored, the
product of the two values), `RiskThresholdId` (resolved at assessment time and stored),
`AssessedOn`, `AssessedByEmployeeId`, `Justification`, `NextReviewOn`. Regulated entity;
a re-assessment creates a new row rather than editing the previous one.

---

## Schema `Evidence`

### DocumentType *(Catalog)*

`Code` (unique), `Name`, `IsLegallyRequired` (`bool`).

### Document *(Process)*

`DocumentTypeId`, `OriginalFileName`, `ContentType`, `SizeBytes`, `Sha256Hash`, `StorageKey`,
`OwnerEntityType`, `OwnerEntityId`, `SupersedesDocumentId` (optional). Unique on owner + hash,
which is what rejects a duplicate upload. Regulated entity: never hard-deleted, never replaced
in place.

### AuditEntry *(Process)*

| Field | Type | Notes |
|---|---|---|
| `Id` | Guid | UUIDv7 |
| `EntityType` | string | The entity's type name |
| `EntityId` | Guid | |
| `Action` | `AuditAction` enum | `Created`, `Updated`, `Deactivated`, `Activated`, `HardDeleted` |
| `ActingUserId` | string | From `ICurrentUser`, the simulated token's identifier |
| `ActingUserDisplayName` | string | As observed at that moment |
| `OccurredOn` | `DateTimeOffset` | UTC |
| `Reason` | string? | Required for `Deactivated` and `Activated` |
| `BeforeState` | string? | JSON snapshot; null for `Created` |
| `AfterState` | string? | JSON snapshot; null for `HardDeleted` |

Append-only. No `IsActive`, no `RowVersion`. Written exclusively by the audit pipeline behavior.
Indexed on (`EntityType`, `EntityId`, `OccurredOn`) so an auditor can walk one record's history,
and on `OccurredOn` for period reports.

---

## Delete eligibility

| Category | Entities | Hard delete |
|---|---|---|
| Non-regulated catalogs | SkillCategory, Skill, SkillCoverageRequirement, JobPositionRequirement, Course, CourseSkill, CertificationType, AwarenessTopic, DocumentType, Area, Department, ProductionLine, Shift, JobPosition, JobPositionLevel, TrainingAgent | Permitted only when no record references the row |
| Fixed-size configuration | RiskProbabilityLevel, RiskImpactLevel, RiskThreshold | Not exposed at all. These are not regulated records, but removing one would leave the risk matrix incomplete, so no delete operation exists |
| Regulated | Plant, Employee, EmployeeAssignment, Promotion, EmployeeSkill, SkillEvaluation, Certification, CourseSession, CourseSessionAttendee, AwarenessAcknowledgement, MixedCommission, MixedCommissionMember, TrainingPlan, TrainingPlanItem, LaborSkillCertificate, ComplianceReport, ComplianceReportItem, all psychosocial entities, MedicalExamRecord, JobPositionRiskAssessment, Document, AuditEntry, ThematicArea, SpecificOccupation | Rejected unconditionally |

Plant is treated as regulated because it is the legal work centre named on every constancia.
The official STPS catalogs are treated as regulated because deleting a value would orphan the
legal text of issued constancias.
