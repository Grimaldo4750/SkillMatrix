using Microsoft.Extensions.Hosting;
using NSubstitute;
using Shouldly;
using SkillMatrix.Api.Authentication;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Identity;

/// <summary>
/// Covers the two startup rules the identity contract fixes for the simulated scaffold: never
/// enabled in Production, and tokens that are non-empty and unique.
/// </summary>
public sealed class SimulatedIdentityOptionsValidatorTests
{
    [Fact]
    public void Validate_succeeds_when_disabled_regardless_of_environment()
    {
        var validator = new SimulatedIdentityOptionsValidator(ProductionEnvironment());

        var result = validator.Validate(null, new SimulatedIdentityOptions { Enabled = false });

        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Validate_fails_when_enabled_in_production()
    {
        var validator = new SimulatedIdentityOptionsValidator(ProductionEnvironment());

        var result = validator.Validate(null, new SimulatedIdentityOptions { Enabled = true, Tokens = [] });

        result.Failed.ShouldBeTrue();
    }

    [Fact]
    public void Validate_fails_when_a_token_value_is_empty()
    {
        var validator = new SimulatedIdentityOptionsValidator(DevelopmentEnvironment());

        var options = new SimulatedIdentityOptions
        {
            Enabled = true,
            Tokens = [new SimulatedIdentityToken { Token = string.Empty, UserId = "sim-1" }],
        };

        var result = validator.Validate(null, options);

        result.Failed.ShouldBeTrue();
    }

    [Fact]
    public void Validate_fails_when_two_tokens_share_the_same_value()
    {
        var validator = new SimulatedIdentityOptionsValidator(DevelopmentEnvironment());

        var options = new SimulatedIdentityOptions
        {
            Enabled = true,
            Tokens =
            [
                new SimulatedIdentityToken { Token = "same-token", UserId = "sim-1" },
                new SimulatedIdentityToken { Token = "same-token", UserId = "sim-2" },
            ],
        };

        var result = validator.Validate(null, options);

        result.Failed.ShouldBeTrue();
    }

    [Fact]
    public void Validate_succeeds_for_a_well_formed_configuration_outside_production()
    {
        var validator = new SimulatedIdentityOptionsValidator(DevelopmentEnvironment());

        var options = new SimulatedIdentityOptions
        {
            Enabled = true,
            Tokens =
            [
                new SimulatedIdentityToken { Token = "token-a", UserId = "sim-1" },
                new SimulatedIdentityToken { Token = "token-b", UserId = "sim-2" },
            ],
        };

        var result = validator.Validate(null, options);

        result.Succeeded.ShouldBeTrue();
    }

    private static IHostEnvironment ProductionEnvironment() => FakeEnvironment(Environments.Production);

    private static IHostEnvironment DevelopmentEnvironment() => FakeEnvironment(Environments.Development);

    private static IHostEnvironment FakeEnvironment(string name)
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns(name);
        return environment;
    }
}
