using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Application.Identity;
using VMCT.Domain.Entities;

namespace VMCT.Application.Identity.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IRepository<User> users,
    IRepository<UserActivityLog> activityLogs,
    IPasswordHashService passwords) : IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FirstOrDefaultAsync(candidate => candidate.Id == request.UserId, cancellationToken);
        if (user is null || !user.IsActive || string.IsNullOrEmpty(user.PasswordHash) ||
            !passwords.Verify(user.PasswordHash, request.CurrentPassword))
            return false;

        user.PasswordHash = passwords.Hash(request.NewPassword);
        user.MustChangePassword = false;
        activityLogs.Add(new UserActivityLog
        {
            Id = Guid.NewGuid(),
            ActorUserId = user.Id,
            TargetUserId = user.Id,
            Action = "password_changed",
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        await users.SaveChangesAsync(cancellationToken);
        return true;
    }
}
