using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.API.Contracts.TaskItems;

public record UpdateTaskItemRequest(
    string Title,
    string? Description,
    DateOnly? DueDate,
    TaskItemPriority Priority,
    Guid UserId);