using TaskManagementSystem.Domain.Constants;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskComments.Commands.CreateTaskComment;

public class CreateTaskCommentCommandValidator 
    : AbstractValidator<CreateTaskCommentCommand>
{
    public CreateTaskCommentCommandValidator()
    {
        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Yorum içeriği boş olamaz")
            .MaximumLength(TaskCommentConstraints.ContentMaxLength)
            .WithMessage($"Yorum içeriği en fazla {TaskCommentConstraints.ContentMaxLength} karakter olabilir.");
        
        RuleFor(x => x.TaskItemId)
            .NotEmpty()
            .WithMessage("TaskItemId boş olamaz");
    }
}