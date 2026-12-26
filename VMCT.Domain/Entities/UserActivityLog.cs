using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

[Table("user_activity_logs", Schema = "public")]
public sealed class UserActivityLog : BaseEntity
{
    public Guid? ActorUserId { get; set; }
    public Guid? TargetUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
}
