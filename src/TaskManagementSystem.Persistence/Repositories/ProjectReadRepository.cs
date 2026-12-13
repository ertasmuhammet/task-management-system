using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Persistence.Context;

namespace TaskManagementSystem.Persistence.Repositories;

public class ProjectReadRepository : ReadRepository<Project>, IProjectReadRepository
{
    public ProjectReadRepository(AppDbContext context) : base(context) {}
    public async Task<PagedResponse<ProjectListItemDto>> GetPagedAsync(
        ProjectQueryParameters queryParameters,
        bool tracking = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Project> query = GetAll(false);

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            query = query.Where(project =>
                project.Name.Contains(queryParameters.Search) ||
                (project.Description != null &&
                    project.Description.Contains(queryParameters.Search)));
        }

        if (queryParameters.IsActive.HasValue)
        {
            query = query.Where(project =>
                project.IsActive == queryParameters.IsActive.Value);
        }

        if (queryParameters.UserId.HasValue)
        {
            query = query.Where(
                project => project.TaskItems.Any(
                    taskItem => taskItem.UserId == queryParameters.UserId));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = queryParameters.SortBy?.ToLowerInvariant() switch
        {
            "name" => queryParameters.SortDirection?.ToLowerInvariant() == "desc"
                ? query.OrderByDescending(project => project.Name)
                : query.OrderBy(project => project.Name),

            "startdate" => queryParameters.SortDirection?.ToLowerInvariant() == "desc"
                ? query.OrderByDescending(project => project.StartDate)
                : query.OrderBy(project => project.StartDate),

            "enddate" => queryParameters.SortDirection?.ToLowerInvariant() == "desc"
                ? query.OrderByDescending(project => project.EndDate)
                : query.OrderBy(project => project.EndDate),

            "isactive" => queryParameters.SortDirection?.ToLowerInvariant() == "desc"
                ? query.OrderByDescending(project => project.IsActive)
                : query.OrderBy(project => project.IsActive),

            _ => query.OrderBy(project => project.Name)
        };

        var items = await query
            .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .Select(project => new ProjectListItemDto(
                project.Id,
                project.Name,
                project.Description,
                project.StartDate,
                project.EndDate,
                project.IsActive))
            .ToListAsync(cancellationToken);

        return new PagedResponse<ProjectListItemDto>
        {
            Items = items,
            PageNumber = queryParameters.PageNumber,
            PageSize = queryParameters.PageSize,
            TotalCount = totalCount
        };
    }
}