using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandHandler
    : IRequestHandler<UpdateProjectCommand, Unit>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly IProjectWriteRepository _projectWriteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectCommandHandler(
        IProjectReadRepository projectReadRepository, 
        IProjectWriteRepository projectWriteRepository,
        IUnitOfWork unitOfWork)
    {
        _projectReadRepository = projectReadRepository;
        _projectWriteRepository = projectWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectReadRepository
            .GetByIdAsync(request.Id, true, cancellationToken);

        if (project is null)
        {
            throw new NotFoundException("Project", request.Id);
        }

        var normalizedProjectName = request.Name.Trim();

        var projectNameExists = await _projectReadRepository.AnyAsync(
            p => p.Name == normalizedProjectName && p.Id != request.Id,
            false,
            cancellationToken);

        if (projectNameExists)
        {
            throw new AlreadyExistsException("Project", "Ad", normalizedProjectName);
        }

        project.Name = normalizedProjectName;
        project.Description = request.Description;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.IsActive = request.IsActive;
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}