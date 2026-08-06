using Asp.Versioning;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Serilog;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Middleware;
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

    builder.Services
        .AddOptions<SimulatedIdentityOptions>()
        .Bind(builder.Configuration.GetSection(SimulatedIdentityOptions.SectionName))
        .ValidateOnStart();
    builder.Services.AddSingleton<IValidateOptions<SimulatedIdentityOptions>, SimulatedIdentityOptionsValidator>();

    builder.Services
        .AddAuthentication(SimulatedTokenAuthenticationHandler.SchemeName)
        .AddScheme<AuthenticationSchemeOptions, SimulatedTokenAuthenticationHandler>(
            SimulatedTokenAuthenticationHandler.SchemeName,
            _ => { });

    var authorizationBuilder = builder.Services.AddAuthorizationBuilder();
    foreach (var scope in Scopes.All)
    {
        authorizationBuilder.AddPolicy(scope, policy => policy.RequireClaim(SimulatedIdentityClaimTypes.Scope, scope));
    }

    authorizationBuilder.AddPolicy(
        Scopes.PeopleReadOrSelf,
        policy => policy.RequireAssertion(context => context.User.HasClaim(claim =>
            claim.Type == SimulatedIdentityClaimTypes.Scope
            && (claim.Value == Scopes.PeopleRead || claim.Value == Scopes.SelfRead))));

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
