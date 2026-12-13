using TaskManagementSystem.Domain.Constants;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(project => project.Id)
            .NotEmpty()
            .WithMessage("Proje Id'si boş olamaz.");

        RuleFor(project => project.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Proje adı boş olamaz.")
            .MaximumLength(ProjectConstraints.NameMaxLength)
            .WithMessage($"Proje adı {ProjectConstraints.NameMaxLength} karakterden uzun olamaz.");

        RuleFor(project => project.Description)
            .MaximumLength(ProjectConstraints.DescriptionMaxLength)
            .WithMessage($"Proje açıklaması {ProjectConstraints.DescriptionMaxLength} karakterden uzun olamaz.");

        RuleFor(project => project.EndDate)
            .GreaterThanOrEqualTo(project => project.StartDate)
            .When(project =>
                project.StartDate.HasValue &&
                project.EndDate.HasValue)
            .WithMessage("Proje başlangıç tarihi, bitiş tarihinden sonra olamaz.");
    }
}