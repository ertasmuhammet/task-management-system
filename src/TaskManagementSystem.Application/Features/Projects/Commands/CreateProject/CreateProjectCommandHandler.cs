using System.Reflection.Metadata.Ecma335;
using MediatR;
using TaskManagementSystem.Application.Abstractions.Persistence.Repositories;
using TaskManagementSystem.Application.Common.Exceptions;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Application.Abstractions.Persistence.UnitOfWorks;

namespace TaskManagementSystem.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandHandler 
    : IRequestHandler<CreateProjectCommand, CreateProjectCommandResponse>
{
    private readonly IProjectReadRepository _projectReadRepository;
    private readonly IProjectWriteRepository _projectWriteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProjectCommandHandler(
        IProjectReadRepository projectReadRepository,
        IProjectWriteRepository projectWriteRepository,
        IUnitOfWork unitOfWork)
    {
        _projectReadRepository = projectReadRepository;
        _projectWriteRepository = projectWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateProjectCommandResponse> Handle(
        CreateProjectCommand command,
        CancellationToken cancellationToken = default)
    {
        var normalizedProjectName = command.Name.Trim();

        var projectAlreadyExists = await _projectReadRepository
            .AnyAsync(
                project => project.Name == normalizedProjectName,
                tracking : false,
                cancellationToken);
        
        if(projectAlreadyExists)
        {
            throw new AlreadyExistsException("Project", "Ad", normalizedProjectName);
        }

        var project = new Project
        {
            Name = normalizedProjectName,
            Description = command.Description,
            StartDate = command.StartDate,
            EndDate = command.EndDate
        };

        await _projectWriteRepository.AddAsync(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return new CreateProjectCommandResponse(
            project.Id,
            project.Name,
            project.CreatedAt
        );
    }
}