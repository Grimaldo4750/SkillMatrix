using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillMatrix.Persistence.Providers.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Organization");

            migrationBuilder.EnsureSchema(
                name: "Evidence");

            migrationBuilder.EnsureSchema(
                name: "Competency");

            migrationBuilder.EnsureSchema(
                name: "Compliance");

            migrationBuilder.EnsureSchema(
                name: "People");

            migrationBuilder.EnsureSchema(
                name: "Risk");

            migrationBuilder.CreateTable(
                name: "AuditEntries",
                schema: "Evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    ActingUserId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActingUserDisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OccurredOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BeforeState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AfterState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AwarenessTopics",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppliesToAllEmployees = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwarenessTopics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CertificationTypes",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IssuerCategory = table.Column<int>(type: "int", nullable: false),
                    ValidityMonths = table.Column<int>(type: "int", nullable: true),
                    RequiresDocument = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                schema: "Evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsLegallyRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "People",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaternalSurname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MaternalSurname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Curp = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    Rfc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    SocialSecurityNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TerminationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CorporateEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plants",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LegalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Rfc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TimeZoneId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskImpactLevels",
                schema: "Risk",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ColorToken = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskImpactLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskProbabilityLevels",
                schema: "Risk",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ColorToken = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskProbabilityLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskThresholds",
                schema: "Risk",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumScore = table.Column<int>(type: "int", nullable: false),
                    MaximumScore = table.Column<int>(type: "int", nullable: false),
                    RiskLevelName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ColorToken = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskThresholds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SkillCategories",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpecificOccupations",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficialCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OfficialName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EnglishLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificOccupations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ThematicAreas",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OfficialCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OfficialName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EnglishLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThematicAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                schema: "Evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Sha256Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OwnerEntityType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OwnerEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupersedesDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalSchema: "Evidence",
                        principalTable: "DocumentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeIdentities",
                schema: "People",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeIdentities", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_EmployeeIdentities_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SevereTraumaticEventRecords",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReportedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ReferralMade = table.Column<bool>(type: "bit", nullable: false),
                    ReferralDetail = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FollowUpStatus = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SevereTraumaticEventRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SevereTraumaticEventRecords_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingAgents",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LegalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Rfc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    StpsRegistrationNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    RegistrationValidUntil = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingAgents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingAgents_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Areas",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Areas_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComplianceReports",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    TotalCertificates = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplianceReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplianceReports_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MixedCommissions",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EstablishedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    RegistrationIdentifier = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ValidTo = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsLegallyRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MixedCommissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MixedCommissions_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PsychosocialCampaigns",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Instrument = table.Column<int>(type: "int", nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PsychosocialCampaigns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PsychosocialCampaigns_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Shifts",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CrossesMidnight = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shifts_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsCritical = table.Column<bool>(type: "bit", nullable: false),
                    Expires = table.Column<bool>(type: "bit", nullable: false),
                    ValidityMonths = table.Column<int>(type: "int", nullable: true),
                    RequiresCertification = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_SkillCategories_SkillCategoryId",
                        column: x => x.SkillCategoryId,
                        principalSchema: "Competency",
                        principalTable: "SkillCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DurationHours = table.Column<int>(type: "int", nullable: false),
                    Modality = table.Column<int>(type: "int", nullable: false),
                    ThematicAreaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SpecificOccupationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsLegallyMandatory = table.Column<bool>(type: "bit", nullable: false),
                    ValidityMonths = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_SpecificOccupations_SpecificOccupationId",
                        column: x => x.SpecificOccupationId,
                        principalSchema: "Compliance",
                        principalTable: "SpecificOccupations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Courses_ThematicAreas_ThematicAreaId",
                        column: x => x.ThematicAreaId,
                        principalSchema: "Compliance",
                        principalTable: "ThematicAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AwarenessAcknowledgements",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AwarenessTopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcknowledgedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwarenessAcknowledgements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AwarenessAcknowledgements_AwarenessTopics_AwarenessTopicId",
                        column: x => x.AwarenessTopicId,
                        principalSchema: "Competency",
                        principalTable: "AwarenessTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AwarenessAcknowledgements_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AwarenessAcknowledgements_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalExamRecords",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExamType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PerformedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ResultSummary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalExamRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalExamRecords_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalExamRecords_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Certifications",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CertificationTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FolioNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IssuedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiresOn = table.Column<DateOnly>(type: "date", nullable: true),
                    IssuingTrainingAgentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IssuingBodyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupersedesCertificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Certifications_CertificationTypes_CertificationTypeId",
                        column: x => x.CertificationTypeId,
                        principalSchema: "Competency",
                        principalTable: "CertificationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Certifications_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Certifications_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Certifications_TrainingAgents_IssuingTrainingAgentId",
                        column: x => x.IssuingTrainingAgentId,
                        principalSchema: "Competency",
                        principalTable: "TrainingAgents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AreaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Departments_Areas_AreaId",
                        column: x => x.AreaId,
                        principalSchema: "Organization",
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MixedCommissionMembers",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MixedCommissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RepresentedSide = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    MemberFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    MemberTo = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MixedCommissionMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MixedCommissionMembers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MixedCommissionMembers_MixedCommissions_MixedCommissionId",
                        column: x => x.MixedCommissionId,
                        principalSchema: "Compliance",
                        principalTable: "MixedCommissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingPlans",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MixedCommissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingPlans_MixedCommissions_MixedCommissionId",
                        column: x => x.MixedCommissionId,
                        principalSchema: "Compliance",
                        principalTable: "MixedCommissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingPlans_Plants_PlantId",
                        column: x => x.PlantId,
                        principalSchema: "Organization",
                        principalTable: "Plants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationalEnvironmentEvaluations",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PsychosocialCampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Result = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EvaluatedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationalEnvironmentEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationalEnvironmentEvaluations_PsychosocialCampaigns_PsychosocialCampaignId",
                        column: x => x.PsychosocialCampaignId,
                        principalSchema: "Compliance",
                        principalTable: "PsychosocialCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PsychosocialAssessments",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PsychosocialCampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RiskLevel = table.Column<int>(type: "int", nullable: false),
                    RecordedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PsychosocialAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PsychosocialAssessments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PsychosocialAssessments_PsychosocialCampaigns_PsychosocialCampaignId",
                        column: x => x.PsychosocialCampaignId,
                        principalSchema: "Compliance",
                        principalTable: "PsychosocialCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PsychosocialControlMeasures",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PsychosocialCampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ResponsibleEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PsychosocialControlMeasures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PsychosocialControlMeasures_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PsychosocialControlMeasures_Employees_ResponsibleEmployeeId",
                        column: x => x.ResponsibleEmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PsychosocialControlMeasures_PsychosocialCampaigns_PsychosocialCampaignId",
                        column: x => x.PsychosocialCampaignId,
                        principalSchema: "Compliance",
                        principalTable: "PsychosocialCampaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSkills",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentProficiency = table.Column<int>(type: "int", nullable: false),
                    AchievedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiresOn = table.Column<DateOnly>(type: "date", nullable: true),
                    LastEvaluatedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Employees_LastEvaluatedByEmployeeId",
                        column: x => x.LastEvaluatedByEmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "Competency",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkillEvaluations",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProficiencyBefore = table.Column<int>(type: "int", nullable: true),
                    ProficiencyAfter = table.Column<int>(type: "int", nullable: false),
                    EvaluationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EvaluatorEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Method = table.Column<int>(type: "int", nullable: false),
                    Outcome = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupersedesEvaluationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CorrectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillEvaluations_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillEvaluations_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillEvaluations_Employees_EvaluatorEmployeeId",
                        column: x => x.EvaluatorEmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillEvaluations_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "Competency",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSessions",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingAgentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstructorEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSessions_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Competency",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSessions_Employees_InstructorEmployeeId",
                        column: x => x.InstructorEmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSessions_TrainingAgents_TrainingAgentId",
                        column: x => x.TrainingAgentId,
                        principalSchema: "Competency",
                        principalTable: "TrainingAgents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSkills",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GrantedProficiency = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSkills_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Competency",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "Competency",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobPositions",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPositions_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "Organization",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionLines",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionLines_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "Organization",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSessionAttendees",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Attended = table.Column<bool>(type: "bit", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    Passed = table.Column<bool>(type: "bit", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSessionAttendees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSessionAttendees_CourseSessions_CourseSessionId",
                        column: x => x.CourseSessionId,
                        principalSchema: "Competency",
                        principalTable: "CourseSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSessionAttendees_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LaborSkillCertificates",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeFullNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmployeeCurpSnapshot = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    PlantLegalNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PlantRfcSnapshot = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    CourseSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DurationHoursSnapshot = table.Column<int>(type: "int", nullable: false),
                    PeriodFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodTo = table.Column<DateOnly>(type: "date", nullable: false),
                    ThematicAreaCodeSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ThematicAreaNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SpecificOccupationCodeSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    SpecificOccupationNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TrainingAgentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingAgentNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TrainingAgentRegistrationSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    FolioNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IssuedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    InstructorEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployerRepresentativeEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkerRepresentativeEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupersedesCertificateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CorrectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LaborSkillCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LaborSkillCertificates_CourseSessions_CourseSessionId",
                        column: x => x.CourseSessionId,
                        principalSchema: "Competency",
                        principalTable: "CourseSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaborSkillCertificates_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalSchema: "Evidence",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LaborSkillCertificates_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LaborSkillCertificates_TrainingAgents_TrainingAgentId",
                        column: x => x.TrainingAgentId,
                        principalSchema: "Competency",
                        principalTable: "TrainingAgents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AwarenessTopicJobPositions",
                schema: "Competency",
                columns: table => new
                {
                    AwarenessTopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwarenessTopicJobPositions", x => new { x.AwarenessTopicId, x.JobPositionsId });
                    table.ForeignKey(
                        name: "FK_AwarenessTopicJobPositions_AwarenessTopics_AwarenessTopicId",
                        column: x => x.AwarenessTopicId,
                        principalSchema: "Competency",
                        principalTable: "AwarenessTopics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AwarenessTopicJobPositions_JobPositions_JobPositionsId",
                        column: x => x.JobPositionsId,
                        principalSchema: "Organization",
                        principalTable: "JobPositions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobPositionLevels",
                schema: "Organization",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Ordinal = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPositionLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPositionLevels_JobPositions_JobPositionId",
                        column: x => x.JobPositionId,
                        principalSchema: "Organization",
                        principalTable: "JobPositions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SkillCoverageRequirements",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionLineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumProficiency = table.Column<int>(type: "int", nullable: false),
                    MinimumQualifiedHeadcount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillCoverageRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillCoverageRequirements_ProductionLines_ProductionLineId",
                        column: x => x.ProductionLineId,
                        principalSchema: "Organization",
                        principalTable: "ProductionLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillCoverageRequirements_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalSchema: "Organization",
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SkillCoverageRequirements_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "Competency",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComplianceReportItems",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ComplianceReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LaborSkillCertificateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplianceReportItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplianceReportItems_ComplianceReports_ComplianceReportId",
                        column: x => x.ComplianceReportId,
                        principalSchema: "Compliance",
                        principalTable: "ComplianceReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComplianceReportItems_LaborSkillCertificates_LaborSkillCertificateId",
                        column: x => x.LaborSkillCertificateId,
                        principalSchema: "Compliance",
                        principalTable: "LaborSkillCertificates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAssignments",
                schema: "People",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionLineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShiftId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    ChangeReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeAssignments_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeAssignments_JobPositionLevels_JobPositionLevelId",
                        column: x => x.JobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeAssignments_ProductionLines_ProductionLineId",
                        column: x => x.ProductionLineId,
                        principalSchema: "Organization",
                        principalTable: "ProductionLines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeAssignments_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalSchema: "Organization",
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobPositionRequirements",
                schema: "Competency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinimumProficiency = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPositionRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPositionRequirements_JobPositionLevels_JobPositionLevelId",
                        column: x => x.JobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobPositionRequirements_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "Competency",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobPositionRiskAssessments",
                schema: "Risk",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RiskProbabilityLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RiskImpactLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    RiskThresholdId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssessedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    AssessedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Justification = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NextReviewOn = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPositionRiskAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobPositionRiskAssessments_Employees_AssessedByEmployeeId",
                        column: x => x.AssessedByEmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobPositionRiskAssessments_JobPositionLevels_JobPositionLevelId",
                        column: x => x.JobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobPositionRiskAssessments_RiskImpactLevels_RiskImpactLevelId",
                        column: x => x.RiskImpactLevelId,
                        principalSchema: "Risk",
                        principalTable: "RiskImpactLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobPositionRiskAssessments_RiskProbabilityLevels_RiskProbabilityLevelId",
                        column: x => x.RiskProbabilityLevelId,
                        principalSchema: "Risk",
                        principalTable: "RiskProbabilityLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobPositionRiskAssessments_RiskThresholds_RiskThresholdId",
                        column: x => x.RiskThresholdId,
                        principalSchema: "Risk",
                        principalTable: "RiskThresholds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Promotions",
                schema: "People",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromJobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ToJobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Justification = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ApprovedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequirementEvaluationSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Promotions_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "People",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Promotions_JobPositionLevels_FromJobPositionLevelId",
                        column: x => x.FromJobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Promotions_JobPositionLevels_ToJobPositionLevelId",
                        column: x => x.ToJobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingPlanItems",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrainingPlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetJobPositionLevelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PlannedHeadcount = table.Column<int>(type: "int", nullable: false),
                    ScheduledFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    ScheduledTo = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingPlanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingPlanItems_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Competency",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingPlanItems_Departments_TargetDepartmentId",
                        column: x => x.TargetDepartmentId,
                        principalSchema: "Organization",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingPlanItems_JobPositionLevels_TargetJobPositionLevelId",
                        column: x => x.TargetJobPositionLevelId,
                        principalSchema: "Organization",
                        principalTable: "JobPositionLevels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingPlanItems_TrainingPlans_TrainingPlanId",
                        column: x => x.TrainingPlanId,
                        principalSchema: "Compliance",
                        principalTable: "TrainingPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Areas_IsActive",
                schema: "Organization",
                table: "Areas",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_PlantId",
                schema: "Organization",
                table: "Areas",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_TenantId",
                schema: "Organization",
                table: "Areas",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_TenantId_PlantId_Code",
                schema: "Organization",
                table: "Areas",
                columns: new[] { "TenantId", "PlantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_TenantId_EntityType_EntityId_OccurredOn",
                schema: "Evidence",
                table: "AuditEntries",
                columns: new[] { "TenantId", "EntityType", "EntityId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditEntries_TenantId_OccurredOn",
                schema: "Evidence",
                table: "AuditEntries",
                columns: new[] { "TenantId", "OccurredOn" });

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_AwarenessTopicId",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                column: "AwarenessTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_DocumentId",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_EmployeeId",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_IsActive",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_TenantId",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessAcknowledgements_TenantId_AwarenessTopicId_EmployeeId_AcknowledgedOn",
                schema: "Competency",
                table: "AwarenessAcknowledgements",
                columns: new[] { "TenantId", "AwarenessTopicId", "EmployeeId", "AcknowledgedOn" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessTopicJobPositions_JobPositionsId",
                schema: "Competency",
                table: "AwarenessTopicJobPositions",
                column: "JobPositionsId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessTopics_IsActive",
                schema: "Competency",
                table: "AwarenessTopics",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessTopics_TenantId",
                schema: "Competency",
                table: "AwarenessTopics",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AwarenessTopics_TenantId_Code",
                schema: "Competency",
                table: "AwarenessTopics",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_CertificationTypeId",
                schema: "Competency",
                table: "Certifications",
                column: "CertificationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_DocumentId",
                schema: "Competency",
                table: "Certifications",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_EmployeeId",
                schema: "Competency",
                table: "Certifications",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_IsActive",
                schema: "Competency",
                table: "Certifications",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_IssuingTrainingAgentId",
                schema: "Competency",
                table: "Certifications",
                column: "IssuingTrainingAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_TenantId",
                schema: "Competency",
                table: "Certifications",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Certifications_TenantId_FolioNumber",
                schema: "Competency",
                table: "Certifications",
                columns: new[] { "TenantId", "FolioNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CertificationTypes_IsActive",
                schema: "Competency",
                table: "CertificationTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CertificationTypes_TenantId",
                schema: "Competency",
                table: "CertificationTypes",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CertificationTypes_TenantId_Code",
                schema: "Competency",
                table: "CertificationTypes",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReportItems_ComplianceReportId",
                schema: "Compliance",
                table: "ComplianceReportItems",
                column: "ComplianceReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReportItems_IsActive",
                schema: "Compliance",
                table: "ComplianceReportItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReportItems_LaborSkillCertificateId",
                schema: "Compliance",
                table: "ComplianceReportItems",
                column: "LaborSkillCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReportItems_TenantId",
                schema: "Compliance",
                table: "ComplianceReportItems",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReportItems_TenantId_LaborSkillCertificateId",
                schema: "Compliance",
                table: "ComplianceReportItems",
                columns: new[] { "TenantId", "LaborSkillCertificateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReports_IsActive",
                schema: "Compliance",
                table: "ComplianceReports",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReports_PlantId",
                schema: "Compliance",
                table: "ComplianceReports",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplianceReports_TenantId",
                schema: "Compliance",
                table: "ComplianceReports",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_IsActive",
                schema: "Competency",
                table: "Courses",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_SpecificOccupationId",
                schema: "Competency",
                table: "Courses",
                column: "SpecificOccupationId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TenantId",
                schema: "Competency",
                table: "Courses",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_TenantId_Code",
                schema: "Competency",
                table: "Courses",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_ThematicAreaId",
                schema: "Competency",
                table: "Courses",
                column: "ThematicAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessionAttendees_CourseSessionId",
                schema: "Competency",
                table: "CourseSessionAttendees",
                column: "CourseSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessionAttendees_EmployeeId",
                schema: "Competency",
                table: "CourseSessionAttendees",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessionAttendees_IsActive",
                schema: "Competency",
                table: "CourseSessionAttendees",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessionAttendees_TenantId",
                schema: "Competency",
                table: "CourseSessionAttendees",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessionAttendees_TenantId_CourseSessionId_EmployeeId",
                schema: "Competency",
                table: "CourseSessionAttendees",
                columns: new[] { "TenantId", "CourseSessionId", "EmployeeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessions_CourseId",
                schema: "Competency",
                table: "CourseSessions",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessions_InstructorEmployeeId",
                schema: "Competency",
                table: "CourseSessions",
                column: "InstructorEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessions_IsActive",
                schema: "Competency",
                table: "CourseSessions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessions_TenantId",
                schema: "Competency",
                table: "CourseSessions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSessions_TrainingAgentId",
                schema: "Competency",
                table: "CourseSessions",
                column: "TrainingAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_CourseId",
                schema: "Competency",
                table: "CourseSkills",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_IsActive",
                schema: "Competency",
                table: "CourseSkills",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_SkillId",
                schema: "Competency",
                table: "CourseSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_TenantId",
                schema: "Competency",
                table: "CourseSkills",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSkills_TenantId_CourseId_SkillId",
                schema: "Competency",
                table: "CourseSkills",
                columns: new[] { "TenantId", "CourseId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_AreaId",
                schema: "Organization",
                table: "Departments",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_IsActive",
                schema: "Organization",
                table: "Departments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_TenantId",
                schema: "Organization",
                table: "Departments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_TenantId_AreaId_Code",
                schema: "Organization",
                table: "Departments",
                columns: new[] { "TenantId", "AreaId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_DocumentTypeId",
                schema: "Evidence",
                table: "Documents",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_IsActive",
                schema: "Evidence",
                table: "Documents",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_TenantId",
                schema: "Evidence",
                table: "Documents",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_TenantId_OwnerEntityType_OwnerEntityId_Sha256Hash",
                schema: "Evidence",
                table: "Documents",
                columns: new[] { "TenantId", "OwnerEntityType", "OwnerEntityId", "Sha256Hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_IsActive",
                schema: "Evidence",
                table: "DocumentTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_TenantId",
                schema: "Evidence",
                table: "DocumentTypes",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_TenantId_Code",
                schema: "Evidence",
                table: "DocumentTypes",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_EmployeeId_EffectiveFrom",
                schema: "People",
                table: "EmployeeAssignments",
                columns: new[] { "EmployeeId", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_IsActive",
                schema: "People",
                table: "EmployeeAssignments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_JobPositionLevelId",
                schema: "People",
                table: "EmployeeAssignments",
                column: "JobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_OneOpenPerEmployee",
                schema: "People",
                table: "EmployeeAssignments",
                columns: new[] { "TenantId", "EmployeeId" },
                unique: true,
                filter: "[EffectiveTo] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_ProductionLineId",
                schema: "People",
                table: "EmployeeAssignments",
                column: "ProductionLineId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_ShiftId",
                schema: "People",
                table: "EmployeeAssignments",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAssignments_TenantId",
                schema: "People",
                table: "EmployeeAssignments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentities_IsActive",
                schema: "People",
                table: "EmployeeIdentities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentities_TenantId",
                schema: "People",
                table: "EmployeeIdentities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeIdentities_TenantId_UserId",
                schema: "People",
                table: "EmployeeIdentities",
                columns: new[] { "TenantId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_EmployeeNumber",
                schema: "People",
                table: "Employees",
                column: "EmployeeNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_IsActive",
                schema: "People",
                table: "Employees",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId",
                schema: "People",
                table: "Employees",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_CorporateEmail",
                schema: "People",
                table: "Employees",
                columns: new[] { "TenantId", "CorporateEmail" },
                unique: true,
                filter: "[CorporateEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_Curp",
                schema: "People",
                table: "Employees",
                columns: new[] { "TenantId", "Curp" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_EmployeeId",
                schema: "Competency",
                table: "EmployeeSkills",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_IsActive",
                schema: "Competency",
                table: "EmployeeSkills",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_LastEvaluatedByEmployeeId",
                schema: "Competency",
                table: "EmployeeSkills",
                column: "LastEvaluatedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_SkillId",
                schema: "Competency",
                table: "EmployeeSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_TenantId",
                schema: "Competency",
                table: "EmployeeSkills",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkills_TenantId_EmployeeId_SkillId",
                schema: "Competency",
                table: "EmployeeSkills",
                columns: new[] { "TenantId", "EmployeeId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionLevels_IsActive",
                schema: "Organization",
                table: "JobPositionLevels",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionLevels_JobPositionId",
                schema: "Organization",
                table: "JobPositionLevels",
                column: "JobPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionLevels_TenantId",
                schema: "Organization",
                table: "JobPositionLevels",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionLevels_TenantId_JobPositionId_Code",
                schema: "Organization",
                table: "JobPositionLevels",
                columns: new[] { "TenantId", "JobPositionId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionLevels_TenantId_JobPositionId_Ordinal",
                schema: "Organization",
                table: "JobPositionLevels",
                columns: new[] { "TenantId", "JobPositionId", "Ordinal" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRequirements_IsActive",
                schema: "Competency",
                table: "JobPositionRequirements",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRequirements_JobPositionLevelId",
                schema: "Competency",
                table: "JobPositionRequirements",
                column: "JobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRequirements_SkillId",
                schema: "Competency",
                table: "JobPositionRequirements",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRequirements_TenantId",
                schema: "Competency",
                table: "JobPositionRequirements",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRequirements_TenantId_JobPositionLevelId_SkillId",
                schema: "Competency",
                table: "JobPositionRequirements",
                columns: new[] { "TenantId", "JobPositionLevelId", "SkillId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_AssessedByEmployeeId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "AssessedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_IsActive",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_JobPositionLevelId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "JobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_RiskImpactLevelId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "RiskImpactLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_RiskProbabilityLevelId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "RiskProbabilityLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_RiskThresholdId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "RiskThresholdId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositionRiskAssessments_TenantId",
                schema: "Risk",
                table: "JobPositionRiskAssessments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositions_DepartmentId",
                schema: "Organization",
                table: "JobPositions",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositions_IsActive",
                schema: "Organization",
                table: "JobPositions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositions_TenantId",
                schema: "Organization",
                table: "JobPositions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPositions_TenantId_DepartmentId_Code",
                schema: "Organization",
                table: "JobPositions",
                columns: new[] { "TenantId", "DepartmentId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_CourseSessionId",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "CourseSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_DocumentId",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_EmployeeId",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_IsActive",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_TenantId",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_TenantId_FolioNumber",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                columns: new[] { "TenantId", "FolioNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LaborSkillCertificates_TrainingAgentId",
                schema: "Compliance",
                table: "LaborSkillCertificates",
                column: "TrainingAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalExamRecords_DocumentId",
                schema: "Compliance",
                table: "MedicalExamRecords",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalExamRecords_EmployeeId",
                schema: "Compliance",
                table: "MedicalExamRecords",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalExamRecords_IsActive",
                schema: "Compliance",
                table: "MedicalExamRecords",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalExamRecords_TenantId",
                schema: "Compliance",
                table: "MedicalExamRecords",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissionMembers_EmployeeId",
                schema: "Compliance",
                table: "MixedCommissionMembers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissionMembers_IsActive",
                schema: "Compliance",
                table: "MixedCommissionMembers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissionMembers_MixedCommissionId_EmployeeId_MemberFrom",
                schema: "Compliance",
                table: "MixedCommissionMembers",
                columns: new[] { "MixedCommissionId", "EmployeeId", "MemberFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissionMembers_TenantId",
                schema: "Compliance",
                table: "MixedCommissionMembers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissions_IsActive",
                schema: "Compliance",
                table: "MixedCommissions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissions_PlantId",
                schema: "Compliance",
                table: "MixedCommissions",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MixedCommissions_TenantId",
                schema: "Compliance",
                table: "MixedCommissions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalEnvironmentEvaluations_IsActive",
                schema: "Compliance",
                table: "OrganizationalEnvironmentEvaluations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalEnvironmentEvaluations_PsychosocialCampaignId",
                schema: "Compliance",
                table: "OrganizationalEnvironmentEvaluations",
                column: "PsychosocialCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalEnvironmentEvaluations_TenantId",
                schema: "Compliance",
                table: "OrganizationalEnvironmentEvaluations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_IsActive",
                schema: "Organization",
                table: "Plants",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_TenantId",
                schema: "Organization",
                table: "Plants",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Plants_TenantId_Code",
                schema: "Organization",
                table: "Plants",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLines_DepartmentId",
                schema: "Organization",
                table: "ProductionLines",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLines_IsActive",
                schema: "Organization",
                table: "ProductionLines",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLines_TenantId",
                schema: "Organization",
                table: "ProductionLines",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLines_TenantId_DepartmentId_Code",
                schema: "Organization",
                table: "ProductionLines",
                columns: new[] { "TenantId", "DepartmentId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EmployeeId",
                schema: "People",
                table: "Promotions",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_FromJobPositionLevelId",
                schema: "People",
                table: "Promotions",
                column: "FromJobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_IsActive",
                schema: "People",
                table: "Promotions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_TenantId",
                schema: "People",
                table: "Promotions",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_ToJobPositionLevelId",
                schema: "People",
                table: "Promotions",
                column: "ToJobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialAssessments_EmployeeId",
                schema: "Compliance",
                table: "PsychosocialAssessments",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialAssessments_IsActive",
                schema: "Compliance",
                table: "PsychosocialAssessments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialAssessments_PsychosocialCampaignId",
                schema: "Compliance",
                table: "PsychosocialAssessments",
                column: "PsychosocialCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialAssessments_TenantId",
                schema: "Compliance",
                table: "PsychosocialAssessments",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialAssessments_TenantId_PsychosocialCampaignId_EmployeeId",
                schema: "Compliance",
                table: "PsychosocialAssessments",
                columns: new[] { "TenantId", "PsychosocialCampaignId", "EmployeeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialCampaigns_IsActive",
                schema: "Compliance",
                table: "PsychosocialCampaigns",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialCampaigns_PlantId",
                schema: "Compliance",
                table: "PsychosocialCampaigns",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialCampaigns_TenantId",
                schema: "Compliance",
                table: "PsychosocialCampaigns",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialControlMeasures_DocumentId",
                schema: "Compliance",
                table: "PsychosocialControlMeasures",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialControlMeasures_IsActive",
                schema: "Compliance",
                table: "PsychosocialControlMeasures",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialControlMeasures_PsychosocialCampaignId",
                schema: "Compliance",
                table: "PsychosocialControlMeasures",
                column: "PsychosocialCampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialControlMeasures_ResponsibleEmployeeId",
                schema: "Compliance",
                table: "PsychosocialControlMeasures",
                column: "ResponsibleEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychosocialControlMeasures_TenantId",
                schema: "Compliance",
                table: "PsychosocialControlMeasures",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskImpactLevels_IsActive",
                schema: "Risk",
                table: "RiskImpactLevels",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiskImpactLevels_TenantId",
                schema: "Risk",
                table: "RiskImpactLevels",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskImpactLevels_TenantId_Value",
                schema: "Risk",
                table: "RiskImpactLevels",
                columns: new[] { "TenantId", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskProbabilityLevels_IsActive",
                schema: "Risk",
                table: "RiskProbabilityLevels",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiskProbabilityLevels_TenantId",
                schema: "Risk",
                table: "RiskProbabilityLevels",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskProbabilityLevels_TenantId_Value",
                schema: "Risk",
                table: "RiskProbabilityLevels",
                columns: new[] { "TenantId", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskThresholds_IsActive",
                schema: "Risk",
                table: "RiskThresholds",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_RiskThresholds_TenantId",
                schema: "Risk",
                table: "RiskThresholds",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskThresholds_TenantId_MinimumScore",
                schema: "Risk",
                table: "RiskThresholds",
                columns: new[] { "TenantId", "MinimumScore" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SevereTraumaticEventRecords_EmployeeId",
                schema: "Compliance",
                table: "SevereTraumaticEventRecords",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_SevereTraumaticEventRecords_IsActive",
                schema: "Compliance",
                table: "SevereTraumaticEventRecords",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SevereTraumaticEventRecords_TenantId",
                schema: "Compliance",
                table: "SevereTraumaticEventRecords",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_IsActive",
                schema: "Organization",
                table: "Shifts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_PlantId",
                schema: "Organization",
                table: "Shifts",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_TenantId",
                schema: "Organization",
                table: "Shifts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_TenantId_PlantId_Code",
                schema: "Organization",
                table: "Shifts",
                columns: new[] { "TenantId", "PlantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillCategories_IsActive",
                schema: "Competency",
                table: "SkillCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCategories_TenantId",
                schema: "Competency",
                table: "SkillCategories",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCategories_TenantId_Code",
                schema: "Competency",
                table: "SkillCategories",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_IsActive",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_ProductionLineId",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                column: "ProductionLineId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_ShiftId",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_SkillId",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_TenantId",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillCoverageRequirements_TenantId_SkillId_ProductionLineId_ShiftId",
                schema: "Competency",
                table: "SkillCoverageRequirements",
                columns: new[] { "TenantId", "SkillId", "ProductionLineId", "ShiftId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_DocumentId",
                schema: "Competency",
                table: "SkillEvaluations",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_EmployeeId_SkillId",
                schema: "Competency",
                table: "SkillEvaluations",
                columns: new[] { "EmployeeId", "SkillId" });

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_EvaluatorEmployeeId",
                schema: "Competency",
                table: "SkillEvaluations",
                column: "EvaluatorEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_IsActive",
                schema: "Competency",
                table: "SkillEvaluations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_SkillId",
                schema: "Competency",
                table: "SkillEvaluations",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillEvaluations_TenantId",
                schema: "Competency",
                table: "SkillEvaluations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_IsActive",
                schema: "Competency",
                table: "Skills",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_SkillCategoryId",
                schema: "Competency",
                table: "Skills",
                column: "SkillCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_TenantId",
                schema: "Competency",
                table: "Skills",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_TenantId_Code",
                schema: "Competency",
                table: "Skills",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SpecificOccupations_IsActive",
                schema: "Compliance",
                table: "SpecificOccupations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificOccupations_OfficialCode",
                schema: "Compliance",
                table: "SpecificOccupations",
                column: "OfficialCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThematicAreas_IsActive",
                schema: "Compliance",
                table: "ThematicAreas",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ThematicAreas_OfficialCode",
                schema: "Compliance",
                table: "ThematicAreas",
                column: "OfficialCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingAgents_EmployeeId",
                schema: "Competency",
                table: "TrainingAgents",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingAgents_IsActive",
                schema: "Competency",
                table: "TrainingAgents",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingAgents_TenantId",
                schema: "Competency",
                table: "TrainingAgents",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_CourseId",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_IsActive",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_TargetDepartmentId",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "TargetDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_TargetJobPositionLevelId",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "TargetJobPositionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_TenantId",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanItems_TrainingPlanId",
                schema: "Compliance",
                table: "TrainingPlanItems",
                column: "TrainingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlans_IsActive",
                schema: "Compliance",
                table: "TrainingPlans",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlans_MixedCommissionId",
                schema: "Compliance",
                table: "TrainingPlans",
                column: "MixedCommissionId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlans_PlantId",
                schema: "Compliance",
                table: "TrainingPlans",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlans_TenantId",
                schema: "Compliance",
                table: "TrainingPlans",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditEntries",
                schema: "Evidence");

            migrationBuilder.DropTable(
                name: "AwarenessAcknowledgements",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "AwarenessTopicJobPositions",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "Certifications",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "ComplianceReportItems",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "CourseSessionAttendees",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "CourseSkills",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "EmployeeAssignments",
                schema: "People");

            migrationBuilder.DropTable(
                name: "EmployeeIdentities",
                schema: "People");

            migrationBuilder.DropTable(
                name: "EmployeeSkills",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "JobPositionRequirements",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "JobPositionRiskAssessments",
                schema: "Risk");

            migrationBuilder.DropTable(
                name: "MedicalExamRecords",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "MixedCommissionMembers",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "OrganizationalEnvironmentEvaluations",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Promotions",
                schema: "People");

            migrationBuilder.DropTable(
                name: "PsychosocialAssessments",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "PsychosocialControlMeasures",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "SevereTraumaticEventRecords",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "SkillCoverageRequirements",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "SkillEvaluations",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "TrainingPlanItems",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "AwarenessTopics",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "CertificationTypes",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "ComplianceReports",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "LaborSkillCertificates",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "RiskImpactLevels",
                schema: "Risk");

            migrationBuilder.DropTable(
                name: "RiskProbabilityLevels",
                schema: "Risk");

            migrationBuilder.DropTable(
                name: "RiskThresholds",
                schema: "Risk");

            migrationBuilder.DropTable(
                name: "PsychosocialCampaigns",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "ProductionLines",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "Shifts",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "Skills",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "JobPositionLevels",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "TrainingPlans",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "CourseSessions",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "Documents",
                schema: "Evidence");

            migrationBuilder.DropTable(
                name: "SkillCategories",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "JobPositions",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "MixedCommissions",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Courses",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "TrainingAgents",
                schema: "Competency");

            migrationBuilder.DropTable(
                name: "DocumentTypes",
                schema: "Evidence");

            migrationBuilder.DropTable(
                name: "Departments",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "SpecificOccupations",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "ThematicAreas",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "People");

            migrationBuilder.DropTable(
                name: "Areas",
                schema: "Organization");

            migrationBuilder.DropTable(
                name: "Plants",
                schema: "Organization");
        }
    }
}
