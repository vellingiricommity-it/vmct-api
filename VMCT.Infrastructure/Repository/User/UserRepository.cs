using UserEntity = VMCT.Domain.Entities.User;
using VMCT.Infrastructure.Interfaces.User;
using VMCT.Infrastructure.DbContext;
using VMCT.Infrastructure.Repository.Base;

namespace VMCT.Infrastructure.Repository.User;

public sealed class UserRepository(VmctDbContext dbContext)
    : BaseRepository<UserEntity, Guid>(dbContext), IUserRepository
{
}
