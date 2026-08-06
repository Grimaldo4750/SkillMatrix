using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Capabilities;

/// <summary>Projects the enforced capabilities into the catalog the identity provider imports.</summary>
public sealed class GetCapabilityCatalogHandler
    : IQueryHandler<GetCapabilityCatalogQuery, IReadOnlyList<CapabilityDescriptor>>
{
    private readonly ICapabilityCatalog catalog;

    /// <summary>Creates the handler over the capability catalog.</summary>
    /// <param name="catalog">The capabilities this application enforces.</param>
    public GetCapabilityCatalogHandler(ICapabilityCatalog catalog) => this.catalog = catalog;

    /// <inheritdoc />
    public ValueTask<IReadOnlyList<CapabilityDescriptor>> Handle(
        GetCapabilityCatalogQuery query,
        CancellationToken cancellationToken) =>
        ValueTask.FromResult(catalog.GetAll());
}
