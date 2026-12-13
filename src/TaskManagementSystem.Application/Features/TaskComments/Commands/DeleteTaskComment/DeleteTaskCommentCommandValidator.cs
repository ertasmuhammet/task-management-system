using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.DeleteTaskComment;

public class DeleteTaskCommentCommandValidator
    : AbstractValidator<DeleteTaskCommentCommand>
{
    public DeleteTaskCommentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Yorum Id'si boş olamaz.");
    }
}