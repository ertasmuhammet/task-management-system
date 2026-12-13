namespace TaskManagementSystem.Domain.Entities;

public class User : AuditableEntity
{
    public required string UserName { get; set; }
    public required string PasswordHash { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<TaskComment> Comments { get; set; } = [];
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<TaskItem> Tasks { get; set; } = [];
}
