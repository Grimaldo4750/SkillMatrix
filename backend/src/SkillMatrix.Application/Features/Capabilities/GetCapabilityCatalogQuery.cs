using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Capabilities;

/// <summary>
/// Asks for the capabilities this application enforces. It is deliberately not tenant-scoped:
/// the catalog describes the application itself, not any organization's records, and the
/// identity provider reads it as an unauthenticated machine with no organization to speak of.
/// </summary>
public sealed record GetCapabilityCatalogQuery : IQuery<IReadOnlyList<CapabilityDescriptor>>;
