namespace SkillMatrix.Domain.Enums;

/// <summary>The kind of body that issues a certification.</summary>
public enum IssuerCategory
{
    /// <summary>Issued by the company itself.</summary>
    Internal = 1,

    /// <summary>Issued through the national competency certification council.</summary>
    Conocer = 2,

    /// <summary>Issued by any other external certifying body.</summary>
    ExternalBody = 3,
}
