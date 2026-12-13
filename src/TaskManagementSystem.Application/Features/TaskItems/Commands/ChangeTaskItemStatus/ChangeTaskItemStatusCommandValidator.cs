using System.Data;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.ChangeTaskItemStatus;

public class ChangeTaskItemStatusCommandValidator : AbstractValidator<ChangeTaskItemStatusCommand>
{
    public ChangeTaskItemStatusCommandValidator()
    {
        RuleFor(t => t.Id)
            .NotEmpty()
            .WithMessage("TaskItem Id'si boş gönderilemez.");

        RuleFor(t => t.Status)
            .IsInEnum()
            .WithMessage("Durum değeri geçersiz");
    }
}