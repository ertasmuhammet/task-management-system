using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;

public record TaskItemQueryParameters(
    int PageNumber,
    int PageSize,    
    string? Search,
    Guid? ProjectId,
    Guid? AssignedUserId,
    TaskItemStatus? Status,
    TaskItemPriority? Priority,
    string? SortBy,
    string? SortDirection
);