using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdHandler
    : IRequestHandler<GetProjectByIdQuery, ProjectDetailDto>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ICurrentUserService _currentUserService;
    public GetProjectByIdHandler(
        IProjectReadRepository projectReadRepository,
        ITaskItemReadRepository taskItemReadRepository,
        ICurrentUserService currentUserService)
    {
        _projectReadRepository = projectReadRepository;
        _taskItemReadRepository = taskItemReadRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectDetailDto> Handle(
        GetProjectByIdQuery request, 
        CancellationToken cancellationToken)
    {
        var project = await _projectReadRepository
            .GetByIdAsync(request.Id, false, cancellationToken);

        if(project is null )
        {
            throw new NotFoundException("Project", request.Id);
        }

        var currentUserId = _currentUserService.UserId ??
            throw new UnauthorizedException("Kullanıcı kimliği doğrulanamadı.");

        if (!_currentUserService.IsAdmin)
        {
            var hasAssignedTask = await _taskItemReadRepository.AnyAsync(
                taskItem => 
                    taskItem.ProjectId == request.Id &&
                    taskItem.UserId == currentUserId,
                false,
                cancellationToken);

            if (!hasAssignedTask)
            {
                throw new ForbiddenException(
                    "Bu projeyi görme yetkiniz bulunmamaktadır.");
            }
        }

        return new ProjectDetailDto(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.IsActive
        );
    }
}