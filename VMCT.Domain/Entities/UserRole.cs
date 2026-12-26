using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

[Table("user_role_mappings", Schema = "public")]
public sealed class UserRole
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}
