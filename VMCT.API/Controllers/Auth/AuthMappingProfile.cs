using VMCT.Application.Identity.Commands.ChangePassword;
using VMCT.Application.Identity.Commands.Login;

namespace VMCT.API.Controllers.Auth;

public static class AuthMappingProfile
{
    public static ChangePasswordCommand ToCommand(this ChangePasswordRequestDto request, Guid userId) =>
        new(userId, request.CurrentPassword, request.NewPassword);

    public static LoginCommand ToCommand(this LoginRequestDto request) =>
        new(request.LoginIdentifier, request.Password);
}
