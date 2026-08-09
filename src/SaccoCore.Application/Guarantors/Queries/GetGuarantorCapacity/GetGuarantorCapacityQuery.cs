using MediatR;
using SaccoCore.Application.Guarantors.Services;

namespace SaccoCore.Application.Guarantors.Queries.GetGuarantorCapacity;

/// <summary>
/// A member's guaranteeing capacity depends on which loan product it's being evaluated against
/// (the guarantor multiplier is a product setting), so the product must be specified explicitly.
/// </summary>
public record GetGuarantorCapacityQuery(Guid MemberId, Guid LoanProductId) : IRequest<GuarantorCapacityResult>;
