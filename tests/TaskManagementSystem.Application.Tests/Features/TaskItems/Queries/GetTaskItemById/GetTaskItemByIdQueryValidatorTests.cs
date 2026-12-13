using FluentValidation.TestHelper;
using TaskManagementSystem.Application.Features.TaskItems.Queries.GetTaskItemById;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Queries.GetTaskItemById;

public class GetTaskItemByIdValidatorTests
{
    private readonly GetTaskItemByIdValidator _validator;

    public GetTaskItemByIdValidatorTests()
    {
        _validator = new GetTaskItemByIdValidator();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenIdIsEmpty()
    {
        var query = new GetTaskItemByIdQuery(Guid.Empty);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenIdIsValid()
    {
        var query = new GetTaskItemByIdQuery(Guid.NewGuid());

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveValidationErrorFor(x => x.Id);
    }
}