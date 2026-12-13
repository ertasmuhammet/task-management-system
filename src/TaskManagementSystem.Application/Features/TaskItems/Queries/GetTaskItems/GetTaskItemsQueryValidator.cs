using FluentValidation;

namespace TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;

public class GetTaskItemsQueryValidator : AbstractValidator<GetTaskItemsQuery>
{
    private static readonly string[] AllowedSortFields =
    {
        "title",
        "description",
        "priority",
        "status"
    };

    private static readonly string[] AllowedSortDirections =
    {
        "asc",
        "desc"
    };

    public GetTaskItemsQueryValidator()
    {
        RuleFor(t => t.PageNumber)
            .GreaterThan(0)
            .WithMessage("Sayfa numarası 0'dan büyük olmalıdır.");
        
        RuleFor(t => t.PageSize)
            .InclusiveBetween(1,100)
            .WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");
        
        RuleFor(t => t.ProjectId)
            .NotEqual(Guid.Empty)
            .When(t => t.ProjectId.HasValue);
        
        RuleFor(t => t.AssignedUserId)
            .NotEqual(Guid.Empty)
            .When(t => t.AssignedUserId.HasValue);

        RuleFor(t => t.Priority)
            .IsInEnum()
            .When(t => t.Priority.HasValue);
        
        RuleFor(t => t.Status)
            .IsInEnum()
            .When(t => t.Status.HasValue);
        
        RuleFor(t => t.SortBy)
            .Must(t => t is null ||
                AllowedSortFields.Contains(t, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Desteklenmeyen bir sıralama alanı gönderildi.");

        RuleFor(t => t.SortDirection)
            .Must(sortDirection => sortDirection is null ||
                AllowedSortDirections.Contains(sortDirection, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Desteklenmeyen bir sıralama alanı gönderildi.");
    }
}