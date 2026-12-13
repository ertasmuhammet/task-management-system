using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;

public class DeleteTaskItemCommandHandler : IRequestHandler<DeleteTaskItemCommand, Unit>
{
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskItemWriteRepository _taskItemWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteTaskItemCommandHandler(
        ITaskItemReadRepository taskItemReadRepository,
        ITaskItemWriteRepository taskItemWriteRepository,
        IUnitOfWork unitOfWork)
    {
        _taskItemReadRepository = taskItemReadRepository;
        _taskItemWriteRepository = taskItemWriteRepository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<Unit> Handle(DeleteTaskItemCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemReadRepository.GetByIdAsync(
            request.Id,
            false,
            cancellationToken);
        
        if(taskItem is null)
        {
            throw new NotFoundException("TaskItem", request.Id);
        }
        
        _taskItemWriteRepository.Remove(taskItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}