using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VMCT.Application.Identity;
using VMCT.Application.Users;
using VMCT.Application.Users.Commands.DeleteUser;
using VMCT.Application.Users.Commands.InviteUser;
using VMCT.Application.Users.Commands.UpdateUser;
using VMCT.Application.Users.Queries.GetUserById;
using VMCT.Application.Users.Queries.GetUserRoles;

namespace VMCT.API.Controllers.Users;

[ApiController]
[Authorize(Policy = "password-changed")]
[Route("api/[controller]")]
public sealed class UsersController(ISender mediator) : ControllerBase
{
    [HttpGet("roles")]
    [Authorize(Policy = PermissionNames.UsersAssignRoles)]
    public Task<IReadOnlyList<string>> GetRoles(CancellationToken cancellationToken) =>
        mediator.Send(UsersMappingProfile.ToRolesQuery(), cancellationToken);

    [HttpGet]
    [Authorize(Policy = PermissionNames.UsersView)]
    public Task<IReadOnlyList<UserDto>> GetAll(CancellationToken cancellationToken) =>
        mediator.Send(UsersMappingProfile.ToQuery(), cancellationToken);

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PermissionNames.UsersView)]
    public async Task<ActionResult<UserDto>> GetById(
        Guid id,
        [FromServices] IValidator<GetUserByIdQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = UsersMappingProfile.ToQuery(id);
        await validator.ValidateAndThrowAsync(query, cancellationToken);
        var user = await mediator.Send(query, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    [Authorize(Policy = PermissionNames.UsersAdd)]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Create(
        CreateUserRequestDto request,
        [FromServices] IValidator<InviteUserCommand> validator,
        CancellationToken cancellationToken)
    {
        var requestedRoles = request.Roles ?? [];
        var canAssignRoles = User.HasClaim("permission", PermissionNames.UsersAssignRoles);
        var roles = canAssignRoles ? requestedRoles : new[] { "Viewer" };
        if (canAssignRoles && !User.IsInRole("SuperAdmin") &&
            roles.Any(role => string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase)))
            return Forbid();
        if (!canAssignRoles && requestedRoles.Any(role => !string.Equals(role, "Viewer", StringComparison.OrdinalIgnoreCase)))
            return Forbid();

        var actor = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(actor, out var actorId))
            return Unauthorized();

        var command = request.ToCommand(roles, actorId);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var user = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PermissionNames.UsersEdit)]
    public async Task<ActionResult<UserDto>> Update(
        Guid id,
        UpdateUserRequestDto request,
        [FromServices] IValidator<UpdateUserCommand> validator,
        CancellationToken cancellationToken)
    {
        var canAssignRoles = User.HasClaim("permission", PermissionNames.UsersAssignRoles);
        if (!canAssignRoles && request.Roles is not null)
            return Forbid();
        if (canAssignRoles && !User.IsInRole("SuperAdmin") &&
            request.Roles?.Any(role => string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase)) == true)
            return Forbid();

        var command = request.ToCommand(id, canAssignRoles ? request.Roles : null);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var user = await mediator.Send(command, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PermissionNames.UsersDelete)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromServices] IValidator<DeleteUserCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = UsersMappingProfile.ToDeleteCommand(id);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var deactivated = await mediator.Send(command, cancellationToken);
        return deactivated ? NoContent() : NotFound();
    }
}
