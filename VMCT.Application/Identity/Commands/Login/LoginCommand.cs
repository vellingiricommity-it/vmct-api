using MediatR;
using VMCT.Application.Identity;

namespace VMCT.Application.Identity.Commands.Login;

public sealed record LoginCommand(string LoginIdentifier, string Password) : IRequest<LoginResponse?>;
