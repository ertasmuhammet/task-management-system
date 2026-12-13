using TaskManagementSystem.Domain.Constants;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator 
    : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Proje adı zorunludur.")
            .MaximumLength(ProjectConstraints.NameMaxLength)
            .WithMessage($"Proje adı en fazla {ProjectConstraints.NameMaxLength} karakter olabilir.");
        
        RuleFor(command => command.Description)
            .MaximumLength(ProjectConstraints.DescriptionMaxLength)
            .WithMessage($"Proje açıklaması en fazla {ProjectConstraints.DescriptionMaxLength} karakter olabilir.");

        RuleFor(command => command.EndDate)
            .GreaterThanOrEqualTo(command => command.StartDate)
            .When(command =>
                    command.StartDate.HasValue
                    && command.EndDate.HasValue)
            .WithMessage("Proje bitiş tarihi başlangıç tarihinden önce olamaz");
    }
}