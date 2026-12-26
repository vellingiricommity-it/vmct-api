using MediatR;
using VMCT.Application.Common.Persistence;
using VMCT.Domain.Entities;

namespace VMCT.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler(IRepository<User> users)
    : IRequestHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.FirstOrDefaultAsync(candidate => candidate.Id == request.Id, cancellationToken);
        if (user is null)
            return false;

        user.IsActive = false;
        await users.SaveChangesAsync(cancellationToken);
        return true;
    }
}
