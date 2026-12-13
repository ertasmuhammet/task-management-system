using MediatR;
using TaskManagementSystem.Application.Common.Models;

namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;

public record GetProjectsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? IsActive = null,
    string? SortBy = null,
    string? SortDirection = null
) : IRequest<PagedResponse<ProjectListItemDto>>;