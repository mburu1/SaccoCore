using MediatR;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Application.Guarantors.Services;
using SaccoCore.Domain.Exceptions;

namespace SaccoCore.Application.Guarantors.Queries.GetGuarantorCapacity;

public class GetGuarantorCapacityQueryHandler : IRequestHandler<GetGuarantorCapacityQuery, GuarantorCapacityResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IGuarantorCapacityService _guarantorCapacityService;

    public GetGuarantorCapacityQueryHandler(IApplicationDbContext context, IGuarantorCapacityService guarantorCapacityService)
    {
        _context = context;
        _guarantorCapacityService = guarantorCapacityService;
    }

    public async Task<GuarantorCapacityResult> Handle(GetGuarantorCapacityQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.LoanProducts.FindAsync([request.LoanProductId], cancellationToken)
            ?? throw new NotFoundException("Loan product not found.");

        return await _guarantorCapacityService.GetAvailableCapacityAsync(request.MemberId, product.GuarantorMultiplier, cancellationToken);
    }
}
