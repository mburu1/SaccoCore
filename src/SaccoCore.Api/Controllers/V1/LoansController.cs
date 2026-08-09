using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Loans.Commands.ApplyForLoan;
using SaccoCore.Application.Loans.Commands.ApproveLoan;
using SaccoCore.Application.Loans.Commands.PostRepayment;
using SaccoCore.Application.Loans.Queries.GetLoanSchedule;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Api.Controllers.V1;

/// <summary>Request bodies for actions where the loan id is already supplied by the route.</summary>
public record ApproveLoanRequest(bool Approved, string? Comments);

public record PostRepaymentRequest(decimal Amount, PaymentChannel Channel, string? Reference);

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly IMediator _mediator;

    public LoansController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<Guid>> Apply(ApplyForLoanCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetSchedule), new { id, version = "1.0" }, id);
    }

    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, ApproveLoanRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ApproveLoanCommand(id, request.Approved, request.Comments), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/repayments")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PostRepayment(Guid id, PostRepaymentRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new PostRepaymentCommand(id, request.Amount, request.Channel, request.Reference), cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/schedule")]
    [ProducesResponseType(typeof(IReadOnlyCollection<AmortizationScheduleEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<AmortizationScheduleEntryDto>>> GetSchedule(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await _mediator.Send(new GetLoanScheduleQuery(id), cancellationToken);
        return Ok(schedule);
    }
}
