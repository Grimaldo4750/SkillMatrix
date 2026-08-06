namespace SkillMatrix.Api.Contracts.Compliance;

/// <summary>Body of a request to create a document type.</summary>
public sealed class CreateDocumentTypeRequest
{
    /// <summary>Short code, unique across all types.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the type.</summary>
    public required string Name { get; init; }

    /// <summary>Whether a document of this type is required by law or an official standard.</summary>
    public required bool IsLegallyRequired { get; init; }
}
