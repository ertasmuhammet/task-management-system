using FluentValidation.TestHelper;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItems;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Queries.GetTaskItems;

public class GetTaskItemsQueryValidatorTests
{
    private readonly GetTaskItemsQueryValidator _validator;

    public GetTaskItemsQueryValidatorTests()
    {
        _validator = new GetTaskItemsQueryValidator();
    }

    private static GetTaskItemsQuery CreateQuery(
        int pageNumber = 1,
        int pageSize = 10,
        string? search = null,
        Guid? projectId = null,
        Guid? assignedUserId = null,
        TaskItemStatus? status = null,
        TaskItemPriority? priority = null,
        string? sortBy = null,
        string? sortDirection = null)
    {
        return new GetTaskItemsQuery(
            pageNumber,
            pageSize,
            search,
            projectId,
            assignedUserId,
            status,
            priority,
            sortBy,
            sortDirection);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPageNumberIsZero()
    {
        var query = CreateQuery(pageNumber: 0);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.PageNumber);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPageNumberIsNegative()
    {
        var query = CreateQuery(pageNumber: -1);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.PageNumber);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_ShouldHaveError_WhenPageSizeIsOutOfRange(int pageSize)
    {
        var query = CreateQuery(pageSize: pageSize);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenProjectIdIsEmpty()
    {
        var query = CreateQuery(projectId: Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.ProjectId);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenAssignedUserIdIsEmpty()
    {
        var query = CreateQuery(assignedUserId: Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.AssignedUserId);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPriorityIsInvalid()
    {
        var query = CreateQuery(
            priority: (TaskItemPriority)99);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Priority);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenStatusIsInvalid()
    {
        var query = CreateQuery(
            status: (TaskItemStatus)99);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenSortByIsInvalid()
    {
        var query = CreateQuery(
            sortBy: "invalidField");

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenSortDirectionIsInvalid()
    {
        var query = CreateQuery(
            sortDirection: "invalidDirection");

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.SortDirection);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenAllParametersAreValid()
    {
        var query = CreateQuery(
            pageNumber: 2,
            pageSize: 20,
            projectId: Guid.NewGuid(),
            assignedUserId: Guid.NewGuid(),
            status: TaskItemStatus.InProgress,
            priority: TaskItemPriority.High,
            sortBy: "title",
            sortDirection: "asc");

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}