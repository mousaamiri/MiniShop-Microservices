using Identity.Api.Dtos;
using Identity.Api.Features.GetCurrentUser;
using Identity.Api.Features.GetUser;
using Identity.Api.Features.GetUsers;
using Identity.Api.Features.UpdateUserActive;
using Identity.Api.Features.UpdateUserRole;
using Identity.Api.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new GetCurrentUserQuery(User.GetUserId()), cancellationToken);
        return Ok(user);
    }

    [HttpGet]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _mediator.Send(new GetUsersQuery(), cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new GetUserQuery(id), cancellationToken);
        return Ok(user);
    }

    [HttpPut("{id:guid}/role")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<UserDto>> UpdateRole(Guid id, UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new UpdateUserRoleCommand(id, request.Role), cancellationToken);
        return Ok(user);
    }

    [HttpPut("{id:guid}/active")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<UserDto>> UpdateActive(Guid id, UpdateActiveRequest request, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new UpdateUserActiveCommand(id, request.IsActive), cancellationToken);
        return Ok(user);
    }
}
