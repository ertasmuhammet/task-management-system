using FluentValidation;

namespace TaskManagementSystem.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectCommandValidator()
    {
        RuleFor(project => project.Id)
            .NotEmpty()
            .WithMessage("Proje Id'si boş olamaz.");
    }
}