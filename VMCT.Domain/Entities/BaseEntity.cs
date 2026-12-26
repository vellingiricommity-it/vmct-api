using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTimeOffset CreatedAtUtc { get; set; }
}
