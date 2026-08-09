using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Savings.Commands.Deposit;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Api.Controllers.V1;

public record DepositRequest(decimal Amount, PaymentChannel Channel, string? Reference);

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class SavingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SavingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{id:guid}/deposits")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deposit(Guid id, DepositRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DepositCommand(id, request.Amount, request.Channel, request.Reference), cancellationToken);
        return NoContent();
    }
}
