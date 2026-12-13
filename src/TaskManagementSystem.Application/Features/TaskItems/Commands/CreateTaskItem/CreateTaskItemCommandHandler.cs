using System.Net;
using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;

public class CreateTaskItemCommandHandler 
    : IRequestHandler<CreateTaskItemCommand, CreateTaskItemCommandResponse>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly IUserReadRepository _userReadRepository;
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskItemWriteRepository _taskItemWriteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskItemCommandHandler(
        IProjectReadRepository projectReadRepository,
        IUserReadRepository userReadRepository,
        ITaskItemReadRepository taskItemReadRepository,
        ITaskItemWriteRepository taskItemWriteRepository,
        IUnitOfWork unitOfWork)
    {
        _projectReadRepository = projectReadRepository;
        _userReadRepository = userReadRepository;
        _taskItemReadRepository = taskItemReadRepository;
        _taskItemWriteRepository = taskItemWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateTaskItemCommandResponse> Handle(
        CreateTaskItemCommand request, 
        CancellationToken cancellationToken)
    {
        var project = await _projectReadRepository.GetByIdAsync(
            request.ProjectId, 
            false, 
            cancellationToken);

        if (project is null)
            throw new NotFoundException("Project", request.ProjectId);

        if (!project.IsActive)
            throw new BusinessRuleException("Proje aktif değil. Görev eklenemez.");

        var user = await _userReadRepository.
            GetByIdAsync(
                request.UserId,
                tracking: false,
                cancellationToken);

        if (user is null)
            throw new NotFoundException("User", request.UserId);

        if (!user.IsActive)
            throw new BusinessRuleException("Kullanıcı aktif değil. Görev eklenemez.");

        var taskItemNameExists = await _taskItemReadRepository.AnyAsync(
            t => t.Title == request.Title && t.ProjectId == request.ProjectId, 
            false, 
            cancellationToken);

        if (taskItemNameExists)
            throw new AlreadyExistsException("TaskItem","Title",request.Title);

        var taskItem = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            Status = TaskItemStatus.Todo,
            ProjectId = request.ProjectId,
            UserId = request.UserId
        };

        await _taskItemWriteRepository.AddAsync(taskItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateTaskItemCommandResponse(taskItem.Id);
    }
}