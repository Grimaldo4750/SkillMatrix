using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkillMatrix.Api;
using SkillMatrix.Persistence;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Hosts the real API in-process for the end-to-end suite. The configured SQL Server database is
/// never touched: the session is swapped for an isolated, per-factory-instance in-memory
/// database, and the identity provider is never contacted — a local scheme mints the same claims
/// a real token carries, so everything from authorization to tenant resolution runs unchanged.
/// </summary>
public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <summary>Bearer token for a caller who may read only their own record.</summary>
    public const string EmployeeToken = "test-employee-token";

    /// <summary>Bearer token for a caller who may read across the catalogs but write nothing.</summary>
    public const string SupervisorToken = "test-supervisor-token";

    /// <summary>Bearer token for a caller who may administer people, competency, and compliance.</summary>
    public const string TrainingAdminToken = "test-training-admin-token";

    /// <summary>Bearer token for a caller holding every capability within one organization.</summary>
    public const string SystemAdminToken = "test-system-admin-token";

    /// <summary>Bearer token for a caller who may also act across organizations.</summary>
    public const string GlobalAdminToken = "test-global-admin-token";

    /// <summary>Bearer token for an administrator of the second organization.</summary>
    public const string OtherTenantAdminToken = "test-other-tenant-admin-token";

    private readonly string databaseName = Guid.NewGuid().ToString("N");

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:SkillMatrix"] = "Server=(unused);Database=(unused);Trusted_Connection=True;",

                // Satisfies startup validation only. No request ever reaches this address,
                // because the authentication scheme below replaces the bearer handler outright.
                ["Gatekeeper:Authority"] = "https://identity.invalid",
                ["Gatekeeper:Audience"] = "skillmatrix",
                // Enabled to satisfy the startup guard, which refuses a fail-open audience
                // outside development. It has no effect here: the scheme registered below
                // replaces the bearer handler, so no audience is ever checked.
                ["Gatekeeper:ValidateAudience"] = "true",
            });
        });

        builder.ConfigureServices(services =>
        {
            var dbContextOptionsDescriptor = services.SingleOrDefault(
                descriptor => descriptor.ServiceType == typeof(DbContextOptions<SkillMatrixDbContext>));

            if (dbContextOptionsDescriptor is not null)
            {
                services.Remove(dbContextOptionsDescriptor);
            }

            services.AddDbContext<SkillMatrixDbContext>(options => options.UseInMemoryDatabase(databaseName));

            services
                .AddAuthentication(TestTokenAuthenticationHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestTokenAuthenticationHandler>(
                    TestTokenAuthenticationHandler.SchemeName,
                    _ => { });
        });
    }
}
