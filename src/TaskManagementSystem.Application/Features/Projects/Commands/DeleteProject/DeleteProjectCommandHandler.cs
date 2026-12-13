using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;
using TaskManagementSystem.Application.Common.Exceptions;

namespace TaskManagementSystem.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler
    : IRequestHandler<DeleteProjectCommand, Unit>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly IProjectWriteRepository _projectWriteRepository;
    private readonly ITaskItemReadRepository _taskItemReadRepository;
    private readonly ITaskItemWriteRepository _taskItemWriteRepository;
    private readonly ITaskCommentWriteRepository _taskCommentWriteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectCommandHandler(
        IProjectReadRepository projectReadRepository,
        IProjectWriteRepository projectWriteRepository,
        ITaskItemReadRepository taskItemReadRepository,
        ITaskItemWriteRepository taskItemWriteRepository,
        ITaskCommentWriteRepository taskCommentWriteRepository,
        IUnitOfWork unitOfWork)
    {
        _projectReadRepository = projectReadRepository;
        _projectWriteRepository = projectWriteRepository;
        _taskItemReadRepository = taskItemReadRepository;
        _taskItemWriteRepository = taskItemWriteRepository;
        _taskCommentWriteRepository = taskCommentWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectReadRepository.GetByIdAsync(
            request.Id,
            tracking: true,
            cancellationToken);

        if (project is null)
        {
            throw new NotFoundException("Project", request.Id);
        }

        // Proje silinince görevleri ve yorumları da silinmiş olarak işaretlenir.
        // Hepsi tek SaveChanges ile kaydedilir: ya hepsi silinir ya hiçbiri.
        var taskItems = await _taskItemReadRepository.GetByProjectIdWithCommentsAsync(
            project.Id,
            cancellationToken);

        _taskCommentWriteRepository.RemoveRange(
            taskItems.SelectMany(taskItem => taskItem.Comments));

        _taskItemWriteRepository.RemoveRange(taskItems);

        _projectWriteRepository.Remove(project);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
