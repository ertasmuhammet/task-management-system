using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.UpdateTaskItem;

public class UpdateTaskItemCommandHandler : IRequestHandler<UpdateTaskItemCommand, Unit>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly IUserReadRepository _userReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateTaskItemCommandHandler(
        ITaskItemReadRepository taskItemReadRepository,
        IUserReadRepository userReadRepository,
        IUnitOfWork unitOfWork)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _userReadRepository = userReadRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Unit> Handle(UpdateTaskItemCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemReadRepository.GetByIdAsync(
            request.Id, 
            true, 
            cancellationToken);
        
        if(taskItem is null)
        {
            throw new NotFoundException("TaskItem", request.Id);
        }

        var taskItemNameExist = await _taskItemReadRepository
            .AnyAsync(t => 
                t.ProjectId == taskItem.ProjectId &&
                t.Title == request.Title &&
                t.Id != request.Id,
                false,
                cancellationToken);
        
        if (taskItemNameExist)
        {
            throw new AlreadyExistsException("TaskItem", "Title", request.Title);
        }

        var user = await _userReadRepository.GetByIdAsync(
            request.UserId,
            false,
            cancellationToken
        );

        if (user is null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        if (!user.IsActive)
        {
            throw new BusinessRuleException("Task aktif olmayan bir kullanıcıya atanamaz.");
        }

        taskItem.Title = request.Title;
        taskItem.Description = request.Description;
        taskItem.DueDate = request.DueDate;
        taskItem.Priority = request.Priority;
        taskItem.UserId = request.UserId;
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}