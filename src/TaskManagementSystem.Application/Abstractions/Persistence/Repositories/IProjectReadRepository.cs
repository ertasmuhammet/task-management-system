using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Abstractions.Persistence.Repositories;

public interface IProjectReadRepository : IReadRepository<Project>
{
    Task<PagedResponse<ProjectListItemDto>> GetPagedAsync(
        ProjectQueryParameters queryParameters,
        bool tracking = false,
        CancellationToken cancellationToken = default);
}