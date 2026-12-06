using MediatR;
using VMCT.Infrastructure.Interfaces.UnitOfWork;
using VMCT.Infrastructure.Interfaces.User;

namespace VMCT.Application.Users.Commands;

public sealed class UpdateUserCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserCommand, UserDto?>
{
    public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var email = request.Email.Trim();
        if (await users.AnyAsync(
                candidate => candidate.Email == email && candidate.Id != request.Id,
                cancellationToken))
        {
            throw new UserEmailAlreadyExistsException(request.Email);
        }

        user.UpdateProfile(request.Name, email);
        users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserDto.From(user);
    }
}
