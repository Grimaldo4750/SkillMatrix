using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SkillMatrix.Persistence;

namespace SkillMatrix.Persistence.Providers.SqlServer;

/// <summary>
/// Confines every SQL Server-specific concern to this one place: the provider NuGet package,
/// the connection-string consumption, retry policy, migrations history table location, and the
/// JSON-column model customization. A future PostgreSQL provider is added as a sibling folder
/// without touching anything outside <c>Providers/SqlServer/</c>.
/// </summary>
public static class SqlServerPersistenceExtensions
{
    /// <summary>Configures the session to use SQL Server with this system's conventions.</summary>
    /// <param name="optionsBuilder">The options being built for the session.</param>
    /// <param name="connectionString">
    /// The connection string, supplied by the maintainer through configuration. Constructing one
    /// from discrete parts is unnecessary here because the maintainer already supplies the full
    /// ADO.NET string, per the migration procedure in <c>quickstart.md</c>.
    /// </param>
    /// <returns>The same builder, for chaining.</returns>
    public static DbContextOptionsBuilder UseSkillMatrixSqlServer(
        this DbContextOptionsBuilder optionsBuilder,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        optionsBuilder.UseSqlServer(connectionString, sqlServerOptions =>
        {
            sqlServerOptions.MigrationsAssembly(typeof(SkillMatrixDbContext).Assembly.GetName().Name);
            sqlServerOptions.MigrationsHistoryTable("__EFMigrationsHistory", SkillMatrixDbContext.EvidenceSchema);
            sqlServerOptions.EnableRetryOnFailure();
        });

        // The row-version concurrency token itself is mapped in the provider-neutral
        // EntityConfiguration<T> base via the core EF Core IsRowVersion() API. Selecting this
        // provider is what makes SQL Server realize it as the native `rowversion` column type;
        // no further provider-specific mapping is required for it.
        optionsBuilder.ReplaceService<IModelCustomizer, SqlServerAuditModelCustomizer>();

        return optionsBuilder;
    }
}
