using System.ComponentModel.DataAnnotations.Schema;

namespace VMCT.Domain.Entities;

public sealed class User
{
    private User()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime? CreatedAt { get; private set; }

    public static User Create(string name, string email)
    {
        var user = new User();
        user.UpdateProfile(name, email);
        return user;
    }

    public static User Rehydrate(Guid id, string name, string email, DateTime? createdAt)
    {
        return new User
        {
            Id = id,
            Name = name,
            Email = email,
            CreatedAt = createdAt
        };
    }

    public void UpdateProfile(string name, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        name = name.Trim();
        email = email.Trim();

        if (name.Length > 150)
        {
            throw new ArgumentOutOfRangeException(nameof(name), "Name cannot exceed 150 characters.");
        }

        if (email.Length > 250)
        {
            throw new ArgumentOutOfRangeException(nameof(email), "Email cannot exceed 250 characters.");
        }

        Name = name;
        Email = email;
    }
}
