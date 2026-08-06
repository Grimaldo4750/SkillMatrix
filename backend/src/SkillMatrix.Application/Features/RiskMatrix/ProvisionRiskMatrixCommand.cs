using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskMatrix;

/// <summary>
/// Brings an organization's risk matrix into existence as a complete set: five probability
/// levels, five impact levels, and the score bands covering one through twenty-five.
///
/// It carries no fields. The matrix has one standard shape, and letting a caller choose the
/// number of levels is exactly what the fixed size exists to prevent — every row is editable
/// afterwards, but the set is created whole or not at all.
/// </summary>
public sealed record ProvisionRiskMatrixCommand : ICommand<RiskMatrixResult>, ITenantScopedRequest;
