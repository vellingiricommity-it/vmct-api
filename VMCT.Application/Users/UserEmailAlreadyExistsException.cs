namespace VMCT.Application.Users;

public sealed class UserEmailAlreadyExistsException(string email)
    : Exception($"A user with email '{email}' already exists.")
{
}
