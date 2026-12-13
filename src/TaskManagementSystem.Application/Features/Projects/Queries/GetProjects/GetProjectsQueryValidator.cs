using FluentValidation;

namespace TaskManagementSystem.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQueryValidator : AbstractValidator<GetProjectsQuery>
{
    private static readonly string[] AllowedSortFields =
    [
        "name",
        "startDate",
        "endDate",
        "isActive"
    ];

    private static readonly string[] AllowedSortDirections =
    [
        "asc",
        "desc"
    ];

    public GetProjectsQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThan(0)
            .WithMessage("Sayfa numarası 0'dan büyük olmalıdır.");

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");

        RuleFor(query => query.SortBy)
            .Must(sortBy => sortBy is null ||
                            AllowedSortFields.Contains(
                                sortBy,
                                StringComparer.OrdinalIgnoreCase))
            .WithMessage("Desteklenmeyen bir sıralama alanı gönderildi.");

        RuleFor(query => query.SortDirection)
            .Must(sortDirection => sortDirection is null ||
                                   AllowedSortDirections.Contains(
                                       sortDirection,
                                       StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortDirection yalnızca 'asc' veya 'desc' olabilir.");
    }
}