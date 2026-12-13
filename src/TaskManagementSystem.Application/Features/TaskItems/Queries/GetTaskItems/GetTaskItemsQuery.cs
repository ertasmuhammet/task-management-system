using MediatR;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;

public record GetTaskItemsQuery(
    int PageNumber = 1,
    int PageSize = 10,    
    string? Search = null,
    Guid? ProjectId = null,
    Guid? AssignedUserId = null,
    TaskItemStatus? Status = null,
    TaskItemPriority? Priority = null,
    string? SortBy = null,
    string? SortDirection = null
) : IRequest<PagedResponse<TaskItemListDto>>;