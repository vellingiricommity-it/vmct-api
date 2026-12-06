using MediatR;
using VMCT.Infrastructure.Interfaces.UnitOfWork;
using VMCT.Infrastructure.Interfaces.User;

namespace VMCT.Application.Users.Commands;

public sealed class DeleteUserCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
        {
            return false;
        }

        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
