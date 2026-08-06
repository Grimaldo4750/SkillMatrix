namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// The capabilities this application enforces, as the identity provider imports them.
///
/// The definitions live in the hosting layer, beside the authorization policies they register,
/// so that the published catalog and the enforcement are the same list rather than two lists
/// kept in step by hand. Publishing a capability no endpoint requires would let an administrator
/// grant a permission that does nothing.
/// </summary>
public interface ICapabilityCatalog
{
    /// <summary>
    /// Every capability, in a fixed order. The order is part of the contract: a repeated
    /// synchronization must not report an addition or removal that did not happen.
    /// </summary>
    /// <returns>The published capabilities.</returns>
    IReadOnlyList<CapabilityDescriptor> GetAll();
}
