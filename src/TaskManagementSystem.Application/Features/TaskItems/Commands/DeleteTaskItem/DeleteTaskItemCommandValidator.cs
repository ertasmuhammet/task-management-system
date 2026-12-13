using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;

public class DeleteTaskItemCommandValidator : AbstractValidator<DeleteTaskItemCommand>
{
    public DeleteTaskItemCommandValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("TaskItem Id'si boş olamaz.");
    }
}