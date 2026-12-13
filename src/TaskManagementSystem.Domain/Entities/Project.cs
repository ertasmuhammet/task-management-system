namespace TaskManagementSystem.Domain.Entities;

public class Project : AuditableEntity
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<TaskItem> TaskItems { get; set; } = [];
}