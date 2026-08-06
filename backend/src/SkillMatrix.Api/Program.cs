using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Serilog;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Middleware;
using SkillMatrix.Api.Tenancy;
using SkillMatrix.Application;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Persistence;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    const string frontendCorsPolicy = "Frontend";
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options => options.AddPolicy(
        frontendCorsPolicy,
        policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

    // Every response is wrapped in our own envelope, including a bad request body. Suppressing
    // the automatic ModelState-invalid short-circuit stops ASP.NET Core from returning its own
    // ProblemDetails-shaped 400 for something like an unrecognized enum value in a request body,
    // ahead of our own validation and exception-handling machinery ever running.
    builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
        options.SuppressModelStateInvalidFilter = true);

    builder.Services
        .AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

    builder.Services.AddSkillMatrixApplication();
    builder.Services.AddSkillMatrixPersistence(builder.Configuration);

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUser, CurrentUser>();

    // Registered twice on purpose: the resolution middleware writes through the concrete type,
    // and everything else reads through the interface and cannot change what it resolved.
    builder.Services.AddScoped<TenantContext>();
    builder.Services.AddScoped<ITenantContext>(provider => provider.GetRequiredService<TenantContext>());

    builder.Services
        .AddOptions<GatekeeperOptions>()
        .Bind(builder.Configuration.GetSection(GatekeeperOptions.SectionName))
        .ValidateOnStart();
    builder.Services.AddSingleton<IValidateOptions<GatekeeperOptions>, GatekeeperOptionsValidator>();

    var gatekeeper = builder.Configuration
        .GetSection(GatekeeperOptions.SectionName)
        .Get<GatekeeperOptions>() ?? new GatekeeperOptions();

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority = gatekeeper.Authority;
            options.Audience = gatekeeper.Audience;
            options.RequireHttpsMetadata = gatekeeper.RequireHttpsMetadata;

            // Inbound claim mapping rewrites the token's own claim names to federation URIs.
            // Left on, every claim this application reads by the name the provider documents
            // would silently resolve to nothing.
            options.MapInboundClaims = false;

            options.TokenValidationParameters.ValidateIssuer = true;
            options.TokenValidationParameters.ValidateLifetime = true;
            options.TokenValidationParameters.ValidateIssuerSigningKey = true;
            options.TokenValidationParameters.ValidateAudience = gatekeeper.ValidateAudience;
            options.TokenValidationParameters.NameClaimType = "name";
            options.TokenValidationParameters.RoleClaimType = "role";

            options.Events = new EnvelopeJwtBearerEvents();
        });

    builder.Services.AddSingleton<IAuthorizationHandler, CapabilityAuthorizationHandler>();
    builder.Services.AddSingleton<ICapabilityCatalog, CapabilityCatalog>();

    var authorizationBuilder = builder.Services.AddAuthorizationBuilder();
    foreach (var capability in Capabilities.All)
    {
        var name = capability.Name;
        authorizationBuilder.AddPolicy(name, policy => policy.AddRequirements(new CapabilityRequirement(name)));
    }

    authorizationBuilder.AddPolicy(
        Capabilities.PeopleReadOrSelf,
        policy => policy.AddRequirements(
            new CapabilityRequirement(Capabilities.PeopleRead, Capabilities.SelfRead)));

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    app.UseMiddleware<ExceptionHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    // Outside development only. In development the https launch profile serves both endpoints, and
    // redirecting the plain-http one turns every cross-origin preflight into a 307 the browser will
    // not follow, so the frontend's CORS handshake fails before the real request is ever made.
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    app.UseCors(frontendCorsPolicy);

    app.UseAuthentication();

    // After authentication, because an ordinary caller's organization comes from a signed claim
    // that does not exist until the token has been validated; before authorization, because a
    // handler may narrow a caller to their own organization's records.
    app.UseMiddleware<TenantResolutionMiddleware>();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "SkillMatrix.Api terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

namespace SkillMatrix.Api
{
    /// <summary>Exposes the entry point's generated host type so the end-to-end test suite can bootstrap it.</summary>
    public partial class Program;
}
