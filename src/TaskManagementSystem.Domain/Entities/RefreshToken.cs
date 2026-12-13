namespace TaskManagementSystem.Domain.Entities;

public class RefreshToken : AuditableEntity
{
    public required string TokenHash { get; set; }
    public DateTime Expires { get; set; }
    public bool IsRevoked { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}