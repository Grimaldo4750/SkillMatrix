using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.CertificationTypes;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.CertificationTypes;

/// <summary>Covers certification type creation: code uniqueness and the issuer category vocabulary.</summary>
public sealed class CertificationTypeTests
{
    private readonly ICertificationTypeRepository certificationTypes = Substitute.For<ICertificationTypeRepository>();

    [Fact]
    public async Task Validation_rejects_an_unknown_issuer_category()
    {
        var validation = new CreateCertificationTypeValidation();

        var result = await validation.ValidateAsync(
            ValidCommand() with { IssuerCategory = "Unknown" }, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateCertificationTypeCommand.IssuerCategory)
            && failure.ErrorMessage == "validation.certificationType.issuerCategory.unknown");
    }

    [Fact]
    public async Task Handle_rejects_a_code_already_in_use()
    {
        certificationTypes.CodeExistsAsync("CT-01", null, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateCertificationTypeHandler(certificationTypes);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        certificationTypes.DidNotReceive().Add(Arg.Any<CertificationType>());
    }

    [Fact]
    public async Task Handle_stages_a_new_type_when_the_code_is_free()
    {
        certificationTypes.CodeExistsAsync("CT-01", null, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateCertificationTypeHandler(certificationTypes);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        result.IssuerCategory.ShouldBe("Conocer");
        certificationTypes.Received(1).Add(Arg.Any<CertificationType>());
    }

    private static CreateCertificationTypeCommand ValidCommand() => new("CT-01", "Welding Level 2", "Conocer", 24, true);
}
