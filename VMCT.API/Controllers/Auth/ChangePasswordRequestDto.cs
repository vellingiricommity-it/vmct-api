namespace VMCT.API.Controllers.Auth;

public sealed record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);
