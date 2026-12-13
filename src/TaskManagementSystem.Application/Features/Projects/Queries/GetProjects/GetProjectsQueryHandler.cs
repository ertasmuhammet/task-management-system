using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Common.Models;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler
    : IRequestHandler<GetProjectsQuery, PagedResponse<ProjectListItemDto>>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectsQueryHandler(
        IProjectReadRepository projectReadRepository,
        ICurrentUserService currentUserService)
    {
        _projectReadRepository = projectReadRepository;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResponse<ProjectListItemDto>> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.UserId ?? 
            throw new UnauthorizedException("Kullanıcının yetkisi bulunamadı.");
            
        Guid? userId = _currentUserService.IsAdmin 
            ? null
            : currentUserId;
        
        var parameters = new ProjectQueryParameters(
            userId,
            request.Search,
            request.IsActive,
            request.SortBy,
            request.SortDirection,
            request.PageNumber,
            request.PageSize);

        return await _projectReadRepository.GetPagedAsync(
            parameters,
            false,
            cancellationToken);
    }
}