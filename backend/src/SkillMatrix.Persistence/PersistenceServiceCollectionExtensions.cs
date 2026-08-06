using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Compliance;
using SkillMatrix.Domain.Repositories.Evidence;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.Repositories.Risk;
using SkillMatrix.Persistence.Providers.SqlServer;
using SkillMatrix.Persistence.Repositories.Competency;
using SkillMatrix.Persistence.Repositories.Compliance;
using SkillMatrix.Persistence.Repositories.Evidence;
using SkillMatrix.Persistence.Repositories.Organization;
using SkillMatrix.Persistence.Repositories.People;
using SkillMatrix.Persistence.Repositories.Risk;
using SkillMatrix.Persistence.Storage;

namespace SkillMatrix.Persistence;

/// <summary>
/// Registers everything the Persistence layer contributes to the composition root: the
/// database session, every repository, the unit of work, the audit snapshot source, the
/// dependency guard, the clock, and the file storage. The Api layer calls this once and
/// otherwise has no reason to know a repository exists.
/// </summary>
public static class PersistenceServiceCollectionExtensions
{
    /// <summary>Registers Persistence services against the given configuration.</summary>
    /// <param name="services">The service collection to register against.</param>
    /// <param name="configuration">
    /// Configuration supplying the <c>ConnectionStrings:SkillMatrix</c> connection string and
    /// the <c>FileStorage</c> section.
    /// </param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSkillMatrixPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SkillMatrix")
            ?? throw new InvalidOperationException(
                "The 'ConnectionStrings:SkillMatrix' connection string is required.");

        services.AddDbContext<SkillMatrixDbContext>(options =>
            options.UseSkillMatrixSqlServer(connectionString));

        services.Configure<FileSystemStorageOptions>(
            configuration.GetSection(FileSystemStorageOptions.SectionName));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuditSnapshotSource, AuditSnapshotSource>();
        services.AddScoped<IDependencyGuard, DependencyGuard>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IFileStorage, FileSystemFileStorage>();

        services.AddScoped<IPlantRepository, PlantRepository>();
        services.AddScoped<IAreaRepository, AreaRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IProductionLineRepository, ProductionLineRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IJobPositionRepository, JobPositionRepository>();
        services.AddScoped<IJobPositionLevelRepository, JobPositionLevelRepository>();

        services.AddScoped<Domain.Repositories.People.IEmployeeRepository, Repositories.People.EmployeeRepository>();
        services.AddScoped<IEmployeeAssignmentRepository, Repositories.People.EmployeeAssignmentRepository>();
        services.AddScoped<IEmployeeIdentityRepository, Repositories.People.EmployeeIdentityRepository>();

        services.AddScoped<ISkillCategoryRepository, SkillCategoryRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<ISkillCoverageRequirementRepository, SkillCoverageRequirementRepository>();
        services.AddScoped<IJobPositionRequirementRepository, JobPositionRequirementRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ICourseSkillRepository, CourseSkillRepository>();
        services.AddScoped<ITrainingAgentRepository, TrainingAgentRepository>();
        services.AddScoped<ICertificationTypeRepository, CertificationTypeRepository>();
        services.AddScoped<IAwarenessTopicRepository, AwarenessTopicRepository>();

        services.AddScoped<IThematicAreaRepository, ThematicAreaRepository>();
        services.AddScoped<ISpecificOccupationRepository, SpecificOccupationRepository>();
        services.AddScoped<IMixedCommissionRepository, MixedCommissionRepository>();
        services.AddScoped<IMixedCommissionMemberRepository, MixedCommissionMemberRepository>();

        services.AddScoped<IRiskProbabilityLevelRepository, RiskProbabilityLevelRepository>();
        services.AddScoped<IRiskImpactLevelRepository, RiskImpactLevelRepository>();
        services.AddScoped<IRiskThresholdRepository, RiskThresholdRepository>();

        services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IAuditEntryRepository, AuditEntryRepository>();

        return services;
    }
}
