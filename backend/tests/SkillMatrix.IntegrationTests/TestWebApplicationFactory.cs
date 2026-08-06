using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkillMatrix.Api;
using SkillMatrix.Persistence;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Hosts the real API in-process for the end-to-end suite. The configured SQL Server database
/// is never touched: the session is swapped for an isolated, per-factory-instance EF Core
/// in-memory database, and the simulated identity tokens below are the only credentials the
/// suite ever presents.
/// </summary>
public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    /// <summary>Bearer token resolving to the Employee role bundle (<c>self:read</c> only).</summary>
    public const string EmployeeToken = "test-employee-token";

    /// <summary>Bearer token resolving to the Supervisor role bundle (read-only across catalogs).</summary>
    public const string SupervisorToken = "test-supervisor-token";

    /// <summary>Bearer token resolving to the TrainingAdmin role bundle (People/Competency/Compliance write).</summary>
    public const string TrainingAdminToken = "test-training-admin-token";

    /// <summary>Bearer token resolving to the SystemAdmin role bundle (every scope).</summary>
    public const string SystemAdminToken = "test-system-admin-token";

    private readonly string databaseName = Guid.NewGuid().ToString("N");

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:SkillMatrix"] = "Server=(unused);Database=(unused);Trusted_Connection=True;",
                ["SimulatedIdentity:Enabled"] = "true",
                ["SimulatedIdentity:Tokens:0:Token"] = EmployeeToken,
                ["SimulatedIdentity:Tokens:0:UserId"] = "test-employee-001",
                ["SimulatedIdentity:Tokens:0:DisplayName"] = "Test Employee",
                ["SimulatedIdentity:Tokens:0:Department"] = "Assembly",
                ["SimulatedIdentity:Tokens:0:Scopes:0"] = "self:read",
                ["SimulatedIdentity:Tokens:1:Token"] = SupervisorToken,
                ["SimulatedIdentity:Tokens:1:UserId"] = "test-supervisor-001",
                ["SimulatedIdentity:Tokens:1:DisplayName"] = "Test Supervisor",
                ["SimulatedIdentity:Tokens:1:Department"] = "Production",
                ["SimulatedIdentity:Tokens:1:Scopes:0"] = "self:read",
                ["SimulatedIdentity:Tokens:1:Scopes:1"] = "org:read",
                ["SimulatedIdentity:Tokens:1:Scopes:2"] = "people:read",
                ["SimulatedIdentity:Tokens:1:Scopes:3"] = "competency:read",
                ["SimulatedIdentity:Tokens:1:Scopes:4"] = "compliance:read",
                ["SimulatedIdentity:Tokens:1:Scopes:5"] = "risk:read",
                ["SimulatedIdentity:Tokens:2:Token"] = TrainingAdminToken,
                ["SimulatedIdentity:Tokens:2:UserId"] = "test-training-admin-001",
                ["SimulatedIdentity:Tokens:2:DisplayName"] = "Test Training Administrator",
                ["SimulatedIdentity:Tokens:2:Department"] = "Human Resources",
                ["SimulatedIdentity:Tokens:2:Scopes:0"] = "self:read",
                ["SimulatedIdentity:Tokens:2:Scopes:1"] = "org:read",
                ["SimulatedIdentity:Tokens:2:Scopes:2"] = "people:read",
                ["SimulatedIdentity:Tokens:2:Scopes:3"] = "people:write",
                ["SimulatedIdentity:Tokens:2:Scopes:4"] = "competency:read",
                ["SimulatedIdentity:Tokens:2:Scopes:5"] = "competency:write",
                ["SimulatedIdentity:Tokens:2:Scopes:6"] = "compliance:read",
                ["SimulatedIdentity:Tokens:2:Scopes:7"] = "compliance:write",
                ["SimulatedIdentity:Tokens:2:Scopes:8"] = "risk:read",
                ["SimulatedIdentity:Tokens:3:Token"] = SystemAdminToken,
                ["SimulatedIdentity:Tokens:3:UserId"] = "test-system-admin-001",
                ["SimulatedIdentity:Tokens:3:DisplayName"] = "Test System Administrator",
                ["SimulatedIdentity:Tokens:3:Department"] = "Information Technology",
                ["SimulatedIdentity:Tokens:3:Scopes:0"] = "self:read",
                ["SimulatedIdentity:Tokens:3:Scopes:1"] = "org:read",
                ["SimulatedIdentity:Tokens:3:Scopes:2"] = "org:write",
                ["SimulatedIdentity:Tokens:3:Scopes:3"] = "people:read",
                ["SimulatedIdentity:Tokens:3:Scopes:4"] = "people:write",
                ["SimulatedIdentity:Tokens:3:Scopes:5"] = "competency:read",
                ["SimulatedIdentity:Tokens:3:Scopes:6"] = "competency:write",
                ["SimulatedIdentity:Tokens:3:Scopes:7"] = "compliance:read",
                ["SimulatedIdentity:Tokens:3:Scopes:8"] = "compliance:write",
                ["SimulatedIdentity:Tokens:3:Scopes:9"] = "risk:read",
                ["SimulatedIdentity:Tokens:3:Scopes:10"] = "risk:write",
                ["SimulatedIdentity:Tokens:3:Scopes:11"] = "audit:read",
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
        });
    }
}
