using FluentValidation;

namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdValidator()
    {
        RuleFor(project => project.Id)
            .NotEmpty()
            .WithMessage("Proje Id'si boş olamaz.");
    }
}