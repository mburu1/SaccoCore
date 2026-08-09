using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SaccoCore.Application.Members.Commands.CreateMember;
using SaccoCore.Application.Members.Queries.GetMemberBalance;
using SaccoCore.Application.Members.Queries.GetMemberById;

namespace SaccoCore.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class MembersController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MemberDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MemberDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMemberByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create(CreateMemberCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id, version = "1.0" }, id);
    }

    /// <summary>
    /// Combined share/savings/outstanding-loan balance - powers the mobile self-service "my
    /// balance" screen, which has no single Domain aggregate to read directly since shares,
    /// savings, and loans are separate aggregate roots.
    /// </summary>
    [HttpGet("{id:guid}/balance")]
    [ProducesResponseType(typeof(MemberBalanceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MemberBalanceDto>> GetBalance(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMemberBalanceQuery(id), cancellationToken);
        return Ok(result);
    }
}
