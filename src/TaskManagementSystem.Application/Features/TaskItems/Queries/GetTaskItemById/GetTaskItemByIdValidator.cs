using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;

public class GetTaskItemByIdValidator : AbstractValidator<GetTaskItemByIdQuery>
{
    public GetTaskItemByIdValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("Task Item Id'si boş olamaz.");
    }
}