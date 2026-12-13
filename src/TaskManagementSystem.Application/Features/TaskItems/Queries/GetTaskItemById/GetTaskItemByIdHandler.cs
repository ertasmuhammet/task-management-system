using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;

public class GetTaskItemByIdHandler 
    : IRequestHandler<GetTaskItemByIdQuery, TaskItemDetailDto>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ICurrentUserService _currentUserService;
    public GetTaskItemByIdHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ICurrentUserService currentUserService)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _currentUserService = currentUserService;
    }
    public async Task<TaskItemDetailDto> Handle(
        GetTaskItemByIdQuery request, 
        CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemReadRepository.GetByIdAsync(
            request.Id, 
            false, 
            cancellationToken);
        
        if (taskItem is null)
        {
            throw new NotFoundException("TaskItem", request.Id);
        }

        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedException(
                "Kullanıcı kimliği doğrulanamadı.");
        
        var hasPermission =
            _currentUserService.IsAdmin ||
            currentUserId == taskItem.UserId;

        if (!hasPermission)
        {
            throw new ForbiddenException(
                "Bu göreve erişim yetkiniz bulunmamaktadır.");
        }

        return new TaskItemDetailDto(
            taskItem.Id,
            taskItem.Title,
            taskItem.Description,
            taskItem.DueDate,
            taskItem.Priority,
            taskItem.Status,
            taskItem.UserId,
            taskItem.ProjectId
        );
    }
}