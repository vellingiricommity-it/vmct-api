using VMCT.Domain.Entities;
using VMCT.Infrastructure.Interfaces.Base;

namespace VMCT.Infrastructure.Interfaces.User;

public interface IUserRepository : IBaseRepository<Domain.Entities.User, Guid>
{
}
