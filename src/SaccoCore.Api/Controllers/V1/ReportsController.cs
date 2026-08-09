using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Reports.Queries.GetLoanAging;
using SaccoCore.Application.Reports.Queries.GetPortfolioAtRisk;

namespace SaccoCore.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("portfolio-at-risk")]
    [ProducesResponseType(typeof(PortfolioAtRiskDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PortfolioAtRiskDto>> GetPortfolioAtRisk(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPortfolioAtRiskQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("loan-aging")]
    [ProducesResponseType(typeof(IReadOnlyCollection<LoanAgingBucketDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<LoanAgingBucketDto>>> GetLoanAging(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetLoanAgingQuery(), cancellationToken);
        return Ok(result);
    }
}
