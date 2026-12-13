using FluentValidation.TestHelper;
using TaskManagementSystem.Application.Features.TaskItems.Commands.DeleteTaskItem;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.DeleteTaskItem;

public class DeleteTaskItemCommandValidatorTests
{
    private readonly DeleteTaskItemCommandValidator _validator = new();

    [Fact]
    public void Validate_ShouldHaveError_WhenIdIsEmpty()
    {
        var command = new DeleteTaskItemCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenAllParametersAreValid()
    {
        var command = new DeleteTaskItemCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}