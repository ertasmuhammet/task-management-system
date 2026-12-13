using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Features.TaskComments.Queries.GetTaskCommentsByTaskItemId;

public class GetTaskCommentsByTaskItemIdQueryHandler
    : IRequestHandler<GetTaskCommentsByTaskItemIdQuery, List<TaskCommentDto>>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskCommentReadRepository _taskCommentReadRepository;
    private readonly ICurrentUserService _currentUserService;
    public GetTaskCommentsByTaskItemIdQueryHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ITaskCommentReadRepository taskCommentReadRepository,
        ICurrentUserService currentUserService)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _taskCommentReadRepository = taskCommentReadRepository;
        _currentUserService = currentUserService;
    }
    public async Task<List<TaskCommentDto>> Handle(GetTaskCommentsByTaskItemIdQuery request, CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemReadRepository.GetByIdAsync(
            request.TaskItemId,
            false,
            cancellationToken);

        if (taskItem is null)
        {
            throw new NotFoundException("TaskItem", request.TaskItemId);
        }

        var currentUserId = _currentUserService.UserId ??
            throw new UnauthorizedException(
                "Kullanıcı kimliği doğrulanamadı.");

        bool hasPermission = _currentUserService.IsAdmin ||
            currentUserId == taskItem.UserId;
        
        if (!hasPermission)
        {
            throw new ForbiddenException(
                "Bu görevin yorumlarını görüntüleme yetkiniz bulunmamaktadır.");
        }

        var comments = await _taskCommentReadRepository.GetCommentsListByTaskItemId(
            request.TaskItemId,
            false,
            cancellationToken);
        
        var response = comments
            .Select(x => new TaskCommentDto(
                x.Id,
                x.Content,
                x.UserId,
                x.User.UserName))
            .ToList();
        
        return response;
    }
}