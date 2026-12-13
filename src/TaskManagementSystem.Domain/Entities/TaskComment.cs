namespace TaskManagementSystem.Domain.Entities;

public class TaskComment : AuditableEntity
{
    public required string Content { get; set; }
    public Guid TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}