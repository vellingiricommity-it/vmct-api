using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

[Table("permission_lookup", Schema = "public")]
public sealed class Permission : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
