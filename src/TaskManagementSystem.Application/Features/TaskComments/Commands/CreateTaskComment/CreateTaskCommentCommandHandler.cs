using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.CreateTaskComment;

public class CreateTaskCommentCommandHandler
    : IRequestHandler<CreateTaskCommentCommand, CreateTaskCommentCommandResponse>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskCommentWriteRepository _taskCommentWriteRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    public CreateTaskCommentCommandHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ITaskCommentWriteRepository taskCommentWriteRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskCommentWriteRepository = taskCommentWriteRepository;
        _taskItemReadRepository = taskItemReadRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }
    public async Task<CreateTaskCommentCommandResponse> Handle(
        CreateTaskCommentCommand request,
        CancellationToken cancellationToken)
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
            throw new UnauthorizedException("Kullanıcı kimliği doğrulanamadı.");

        bool hasPermission =
            _currentUserService.IsAdmin ||
            currentUserId == taskItem.UserId;

        if (!hasPermission)
        {
            throw new ForbiddenException(
                "Bu kullanıcının bu görev için yorum yapma yetkisi bulunmamaktadır.");
        }

        var taskComment = new TaskComment
        {
            Content = request.Content,
            TaskItemId = request.TaskItemId,
            UserId = currentUserId
        };

        await _taskCommentWriteRepository.AddAsync(taskComment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTaskCommentCommandResponse(taskComment.Id);
    }
}