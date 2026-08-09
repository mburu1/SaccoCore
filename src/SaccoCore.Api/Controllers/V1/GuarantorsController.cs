using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Guarantors.Queries.GetGuarantorCapacity;
using SaccoCore.Application.Guarantors.Services;

namespace SaccoCore.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class GuarantorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GuarantorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// A member's guaranteeing capacity depends on which loan product it's evaluated against
    /// (the guarantor multiplier is a per-product setting), hence the required query parameter.
    /// </summary>
    [HttpGet("members/{memberId:guid}/capacity")]
    [ProducesResponseType(typeof(GuarantorCapacityResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuarantorCapacityResult>> GetCapacity(
        Guid memberId,
        [FromQuery] Guid loanProductId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetGuarantorCapacityQuery(memberId, loanProductId), cancellationToken);
        return Ok(result);
    }
}
