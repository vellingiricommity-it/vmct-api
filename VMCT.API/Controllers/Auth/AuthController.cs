using System.Security.Claims;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VMCT.Application.Identity;
using VMCT.Application.Identity.Commands.ChangePassword;
using VMCT.Application.Identity.Commands.Login;

namespace VMCT.API.Controllers.Auth;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(ISender mediator) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting("auth-login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequestDto request,
        [FromServices] IValidator<LoginCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand();
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var response = await mediator.Send(command, cancellationToken);
        return response is null ? Unauthorized() : Ok(response);
    }

    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponse>> ChangePassword(
        ChangePasswordRequestDto request,
        [FromServices] IValidator<ChangePasswordCommand> validator,
        [FromServices] IValidator<LoginCommand> loginValidator,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var loginIdentifier = User.FindFirstValue("login_identifier") ?? User.FindFirstValue(ClaimTypes.Email);
        if (!Guid.TryParse(userIdValue, out var userId) || string.IsNullOrWhiteSpace(loginIdentifier))
            return Unauthorized();

        var command = request.ToCommand(userId);
        await validator.ValidateAndThrowAsync(command, cancellationToken);
        var changed = await mediator.Send(command, cancellationToken);
        if (!changed)
            return BadRequest(new ProblemDetails { Title = "The current password is incorrect." });

        var loginCommand = new LoginCommand(loginIdentifier, request.NewPassword);
        await loginValidator.ValidateAndThrowAsync(loginCommand, cancellationToken);
        var response = await mediator.Send(loginCommand, cancellationToken);
        return response is null ? Unauthorized() : Ok(response);
    }

}
