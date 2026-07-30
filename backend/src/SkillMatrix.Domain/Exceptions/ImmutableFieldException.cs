namespace SkillMatrix.Domain.Exceptions;

/// <summary>
/// Raised when a write targets a field that is fixed by law or by an official instrument, such
/// as the Spanish wording of an official labour-authority catalog value.
/// </summary>
public sealed class ImmutableFieldException : Exception
{
    /// <summary>Creates the exception for the field whose modification was refused.</summary>
    /// <param name="fieldName">The name of the immutable field.</param>
    public ImmutableFieldException(string fieldName)
        : base("error.officialCatalog.officialFieldsAreImmutable") => FieldName = fieldName;

    /// <summary>The name of the field whose modification was refused.</summary>
    public string FieldName { get; }
}
