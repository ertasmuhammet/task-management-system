using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;

public record TaskItemListDto(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TaskItemPriority Priority,
    TaskItemStatus Status, 
    Guid AssignedUserId,
    string AssignedUserName,
    Guid ProjectId,
    string ProjectName
);