using MediatR;
using VMCT.Domain.Entities;
using VMCT.Infrastructure.Interfaces.UnitOfWork;
using VMCT.Infrastructure.Interfaces.User;

namespace VMCT.Application.Users.Commands;

public sealed class CreateUserCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            throw new UserEmailAlreadyExistsException(request.Email);
        }

        var user = User.Create(request.Name, email);

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return UserDto.From(user);
    }
}
