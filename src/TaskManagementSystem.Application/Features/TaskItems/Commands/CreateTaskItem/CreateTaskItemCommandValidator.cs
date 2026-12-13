using TaskManagementSystem.Domain.Constants;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;

public class CreateTaskItemCommandValidator : AbstractValidator<CreateTaskItemCommand>
{
    public CreateTaskItemCommandValidator()
    {
        RuleFor(t => t.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Başlık değeri boş olamaz.")
            .MaximumLength(TaskItemConstraints.TitleMaxLength)
            .WithMessage($"Başlık değeri {TaskItemConstraints.TitleMaxLength} karakterden uzun olamaz.");
        
        RuleFor(t => t.Description)
            .MaximumLength(TaskItemConstraints.DescriptionMaxLength)
            .WithMessage($"Açıklama değeri {TaskItemConstraints.DescriptionMaxLength} karakterden uzun olamaz.");
        
        RuleFor(t => t.DueDate)
            .Must(dueDate => 
                !dueDate.HasValue ||  
                dueDate.Value >= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Son teslim tarihi geçmiş bir tarih olamaz.");
        
        RuleFor(t => t.Priority)
            .IsInEnum()
            .WithMessage("Öncelik değeri geçersiz.");

        RuleFor(t => t.UserId)
            .NotEmpty()
            .WithMessage("Kullanıcı Id değeri boş olamaz.");
        
        RuleFor(t => t.ProjectId)
            .NotEmpty()
            .WithMessage("Proje Id değeri boş olamaz.");
    }
}