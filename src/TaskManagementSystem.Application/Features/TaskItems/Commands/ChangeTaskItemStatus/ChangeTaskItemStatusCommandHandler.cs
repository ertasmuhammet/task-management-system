using MediatR;
using TaskManagementSystem.Application.Abstractions.Authentication;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.ChangeTaskItemStatus;

public class ChangeTaskItemStatusCommandHandler 
    : IRequestHandler<ChangeTaskItemStatusCommand, Unit>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskItemWriteRepository _taskItemWriteRepository;
    private readonly ICurrentUserService _currentUserService; 
    private readonly IUnitOfWork _unitOfWork;
    public ChangeTaskItemStatusCommandHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ITaskItemWriteRepository taskItemWriteRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _taskItemWriteRepository = taskItemWriteRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }
    public async Task<Unit> Handle(
        ChangeTaskItemStatusCommand request, 
        CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemReadRepository.GetByIdAsync(
            request.Id,
            true,
            cancellationToken);
        
        if(taskItem is null)
        {
            throw new NotFoundException("TaskItem", request.Id);
        }

        var currentUserId = _currentUserService.UserId
            ?? throw new UnauthorizedException(
                "Kullanıcı kimliği doğrulanamadı.");

        bool hasPermission = 
            _currentUserService.IsAdmin ||
            currentUserId == taskItem.UserId;
        
        if (!hasPermission)
        {
            throw new ForbiddenException(
                "Bu görevin durumunu değiştirme yetkiniz bulunmamaktadır.");
        }

        bool isValidTransition = taskItem.Status switch
        {
            TaskItemStatus.Todo => 
                request.Status == TaskItemStatus.InProgress,
            
            TaskItemStatus.InProgress =>
                request.Status == TaskItemStatus.Completed,
            
            TaskItemStatus.Completed =>
                request.Status == TaskItemStatus.InProgress,
            
            _ => false
        };

        if (!isValidTransition)
        {
            throw new BusinessRuleException(
                $"TaskItem, {taskItem.Status} durumundan {request.Status} durumuna geçiş yapamaz.");
        }

        taskItem.Status = request.Status;
        _taskItemWriteRepository.Update(taskItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}