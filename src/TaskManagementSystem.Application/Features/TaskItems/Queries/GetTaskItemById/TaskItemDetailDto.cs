using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;

public record TaskItemDetailDto(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TaskItemPriority Priority,
    TaskItemStatus Status,
    Guid UserId,
    Guid ProjectId
);