namespace SkillMatrix.Domain.Repositories;

/// <summary>The fields a catalog listing may be ordered by.</summary>
public enum CatalogSortField
{
    /// <summary>Order by the common name of the record.</summary>
    Name = 1,

    /// <summary>Order by the short code of the record.</summary>
    Code = 2,

    /// <summary>Order by the instant the record was created.</summary>
    CreatedOn = 3,
}
