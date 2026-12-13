using TaskManagementSystem.Domain.Constants;
using FluentValidation.TestHelper;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using TaskManagementSystem.Application.Features.TaskItems.Commands.UpdateTaskItem;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.UpdateTaskItem;

public class UpdateTaskItemCommandValidatorTests
{
    private readonly UpdateTaskItemCommandValidator _validator = new();

    private static UpdateTaskItemCommand CreateCommand(
        Guid? id = null,
        string? title = "Valid tile",
        string? description = null,
        DateOnly? dueDate = null,
        TaskItemPriority priority = TaskItemPriority.High,
        Guid? userId = null)
    {
        return new UpdateTaskItemCommand(
            id ?? Guid.NewGuid(),
            title,
            description,
            dueDate,
            priority,
            userId ?? Guid.NewGuid()
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_ShouldHaveError_WhenTitleIsEmpty(string? title)
    {
        var command = CreateCommand(title: title);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenTitleExceedMaximumLength()
    {
        var command = CreateCommand(title: new string('a', TaskItemConstraints.TitleMaxLength + 1));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDescriptionExceedMaximumLength()
    {
        var command = CreateCommand(description: new string('a', TaskItemConstraints.DescriptionMaxLength + 1));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDueDateIsInThePast()
    {
        var command = CreateCommand(dueDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenPriorityIsInvalid()
    {
        var command = CreateCommand(priority: (TaskItemPriority)9);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Priority);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenUserIdIsEmpty()
    {
        var command = CreateCommand(userId: Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenAllParametersAreValid()
    {
        var command = CreateCommand(
            Guid.NewGuid(),
            new string('a', TaskItemConstraints.TitleMaxLength),
            new string('b', TaskItemConstraints.DescriptionMaxLength),
            DateOnly.FromDateTime(DateTime.UtcNow),
            TaskItemPriority.High,
            Guid.NewGuid()
        );

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}