using FluentValidation;
using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.DeleteTaskComment;

public class DeleteTaskCommentCommandHandler
    : IRequestHandler<DeleteTaskCommentCommand, Unit>
{
    private readonly ITaskCommentReadRepository _taskCommentReadRepository;
    private readonly ITaskCommentWriteRepository _taskCommentWriteRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommentCommandHandler(
        ITaskCommentReadRepository taskCommentReadRepository,
        ITaskCommentWriteRepository taskCommentWriteRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskCommentReadRepository = taskCommentReadRepository;
        _taskCommentWriteRepository = taskCommentWriteRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(
        DeleteTaskCommentCommand request, 
        CancellationToken cancellationToken)
    {
        var taskComment = await _taskCommentReadRepository.GetByIdAsync(
            request.Id, 
            false,
            cancellationToken);
        
        if(taskComment is null)
        {
            throw new NotFoundException("TaskComment", request.Id);
        }

        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedException(
                "Kullanıcı kimliği doğrulanamadı.");
        
        if (currentUserId != taskComment.UserId)
        {
            throw new ForbiddenException(
                "Bu yorumu silme yetkiniz bulunmamaktadır.");
        }

        _taskCommentWriteRepository.Remove(taskComment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}