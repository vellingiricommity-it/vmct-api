using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using VMCT.Application.Users;
using VMCT.Application.Users.Commands;
using VMCT.Application.Users.Queries;

namespace VMCT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<UserDto>> GetAll(CancellationToken cancellationToken)
    {
        return mediator.Send(new GetUsersQuery(), cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new GetUserByIdQuery(id), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await mediator.Send(
                new CreateUserCommand(request.Name, request.Email),
                cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (UserEmailAlreadyExistsException)
        {
            return Conflict(new ProblemDetails { Title = "A user with this email already exists." });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserDto>> Update(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await mediator.Send(
                new UpdateUserCommand(id, request.Name, request.Email),
                cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }
        catch (UserEmailAlreadyExistsException)
        {
            return Conflict(new ProblemDetails { Title = "A user with this email already exists." });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await mediator.Send(new DeleteUserCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public sealed record CreateUserRequest(
    [property: Required, StringLength(150, MinimumLength = 1), RegularExpression(@".*\S.*")] string Name,
    [property: Required, EmailAddress, StringLength(250)] string Email);

public sealed record UpdateUserRequest(
    [property: Required, StringLength(150, MinimumLength = 1), RegularExpression(@".*\S.*")] string Name,
    [property: Required, EmailAddress, StringLength(250)] string Email);
