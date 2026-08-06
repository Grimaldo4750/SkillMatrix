using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Persistence.Providers.SqlServer;

/// <summary>
/// Applies the SQL Server column type for the audit trail's JSON snapshot columns. This is the
/// one place in the solution where that provider-specific type name is allowed to appear,
/// because the constitution confines provider-specific column types to
/// <c>Persistence/Providers/[Provider]/</c>.
/// </summary>
public sealed class SqlServerAuditModelCustomizer : ModelCustomizer
{
    /// <summary>Creates the customizer over the default model-building dependencies.</summary>
    /// <param name="dependencies">Services the default customizer needs.</param>
    public SqlServerAuditModelCustomizer(ModelCustomizerDependencies dependencies)
        : base(dependencies)
    {
    }

    /// <summary>Runs the default model customization, then applies the SQL Server-specific type.</summary>
    /// <param name="modelBuilder">The builder describing the model.</param>
    /// <param name="context">The session the model belongs to.</param>
    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        base.Customize(modelBuilder, context);

        modelBuilder.Entity<AuditEntry>(entity =>
        {
            entity.Property(entry => entry.BeforeState).HasColumnType("nvarchar(max)");
            entity.Property(entry => entry.AfterState).HasColumnType("nvarchar(max)");
        });
    }
}
