using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class TaskItemReadRepository : ReadRepository<TaskItem>, ITaskItemReadRepository
{
    public TaskItemReadRepository(AppDbContext context) : base(context){}

    public async Task<PagedResponse<TaskItemListDto>> GetPagedAsync(
        TaskItemQueryParameters queryParameters, 
        bool tracking = false, 
        CancellationToken cancellationToken = default)
    {
        IQueryable<TaskItem> query = GetAll(tracking);

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            query = query.Where(taskItem => 
                taskItem.Title.Contains(queryParameters.Search) ||
                (taskItem.Description != null &&
                    taskItem.Description.Contains(queryParameters.Search)));
        }

        if (queryParameters.ProjectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == queryParameters.ProjectId.Value);
        }

        if (queryParameters.AssignedUserId.HasValue)
        {
            query = query.Where(t => t.UserId == queryParameters.AssignedUserId.Value);
        }

        if (queryParameters.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == queryParameters.Priority.Value);
        }

        if (queryParameters.Status.HasValue)
        {
            query = query.Where(t => t.Status == queryParameters.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = queryParameters.SortBy?.ToLowerInvariant() switch
        {
            "title" => queryParameters.SortDirection?.ToLowerInvariant() == "desc"
                ? query.OrderByDescending(t => t.Title)
                : query.OrderBy(t => t.Title),

            "description" => queryParameters.SortDirection?.ToLowerInvariant() == "desc" 
                ? query.OrderByDescending(t => t.Description)
                : query.OrderBy(t => t.Description),

            _ => query.OrderBy(t => t.Title)
        };

        var items = await query
            .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .Select(taskItem => new TaskItemListDto(
                taskItem.Id,
                taskItem.Title,
                taskItem.Description,
                taskItem.DueDate,
                taskItem.Priority,
                taskItem.Status,
                taskItem.UserId,
                taskItem.User.UserName,
                taskItem.ProjectId,
                taskItem.Project.Name))
            .ToListAsync(cancellationToken);
        
        return new PagedResponse<TaskItemListDto>
        {
            Items = items,
            PageNumber = queryParameters.PageNumber,
            PageSize = queryParameters.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<TaskItem>> GetByProjectIdWithCommentsAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await Table
            .Include(x => x.Comments)
            .Where(x => x.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }
}
