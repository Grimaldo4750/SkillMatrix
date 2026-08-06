using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.DocumentTypes;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.DocumentTypes;

/// <summary>Covers document type creation and update: code uniqueness.</summary>
public sealed class DocumentTypeTests
{
    private readonly IDocumentTypeRepository documentTypes = Substitute.For<IDocumentTypeRepository>();

    [Fact]
    public async Task Create_rejects_a_code_already_in_use()
    {
        documentTypes.CodeExistsAsync("DT-01", null, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateDocumentTypeHandler(documentTypes);

        await Should.ThrowAsync<ConflictException>(async () => await handler.Handle(
            new CreateDocumentTypeCommand("DT-01", "Signed Constancia", true), CancellationToken.None));

        documentTypes.DidNotReceive().Add(Arg.Any<DocumentType>());
    }

    [Fact]
    public async Task Create_stages_a_new_type_when_the_code_is_free()
    {
        documentTypes.CodeExistsAsync("DT-01", null, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateDocumentTypeHandler(documentTypes);

        var result = await handler.Handle(new CreateDocumentTypeCommand("DT-01", "Signed Constancia", true), CancellationToken.None);

        result.IsLegallyRequired.ShouldBeTrue();
        documentTypes.Received(1).Add(Arg.Any<DocumentType>());
    }
}
