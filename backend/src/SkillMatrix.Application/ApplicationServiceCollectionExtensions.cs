using System.Reflection;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Behaviors;
using SkillMatrix.Application.Common.Mapping;

namespace SkillMatrix.Application;

/// <summary>
/// Registers everything the Application layer contributes to the composition root: the
/// mediator and its handlers, every validator, the mapping configuration, and the four
/// pipeline behaviors in the order that gives the pipeline its shape.
///
/// The <c>AddMediator</c> call below MUST live in this project, not in the Api layer that
/// calls this method: the Mediator source generator only sees the lifetime an
/// <c>AddMediator</c> call requests when that call is part of the same compilation the
/// generator runs against, and the generator runs against this project because this is where
/// the handlers live.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>Registers Application services.</summary>
    /// <param name="services">The service collection to register against.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSkillMatrixApplication(this IServiceCollection services)
    {
        services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        MappingConfiguration.Build();

        services.AddScoped<ISelfAccessNarrowing, SelfAccessNarrowing>();

        // Registered outermost first: Logging observes every operation regardless of outcome;
        // Tenant validation refuses an unpartitioned request before it can read or write across
        // organizations; Validation refuses a malformed request before anything is staged;
        // Transaction commits once the handler and the audit trail have both staged their
        // changes; Audit runs innermost, right after the handler, so its rows are captured before
        // Transaction commits and are never written for a request Validation already refused.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TenantValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(AuditBehavior<,>));

        return services;
    }
}
