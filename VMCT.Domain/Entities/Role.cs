using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

[Table("role_lookup", Schema = "public")]
public sealed class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
