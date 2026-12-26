using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

[Table("users", Schema = "public")]
public sealed class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    [Column("email")]
    public string LoginIdentifier { get; set; } = string.Empty;
    [Column("normalized_email")]
    public string NormalizedLoginIdentifier { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public bool MustChangePassword { get; set; } = true;
}
