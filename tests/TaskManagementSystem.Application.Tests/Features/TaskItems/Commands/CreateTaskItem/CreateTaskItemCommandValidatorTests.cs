using TaskManagementSystem.Domain.Constants;
using System.IO.Compression;
using FluentValidation.TestHelper;
using Microsoft.VisualBasic;
using TaskManagementSystem.Application.Features.TaskItems.Commands.CreateTaskItem;
using TaskManagementSystem.Domain.Enums;

namespace TaskManagementSystem.Application.Tests.Features.TaskItems.Commands.CreateTaskItem;

public class CreateTaskItemCommandValidatorTests
{
    private readonly CreateTaskItemCommandValidator _validator = new();

    private static CreateTaskItemCommand CreateCommand(
        string? title = "Valid Title",
        string? description = null,
        DateOnly? dueDate = null,
        TaskItemPriority priority = TaskItemPriority.Low,
        Guid? userId = null,
        Guid? projectId = null)
    {
        return new CreateTaskItemCommand(
            title,
            description,
            dueDate,
            priority,
            userId ?? Guid.NewGuid(),
            projectId ?? Guid.NewGuid());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_ShouldHaveError_WhenTitleIsEmpty(string title)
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
    public void Validate_ShouldNotHaveError_WhenTitleIsAtMaximumLength()
    {
        var command = CreateCommand(title: new string('a', TaskItemConstraints.TitleMaxLength));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDescriptionExceedMaximumLength()
    {
        var command = CreateCommand(description: new string('a', TaskItemConstraints.DescriptionMaxLength + 1));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenDescriptionIsAtMaximumLength()
    {
        var command = CreateCommand(description: new string('a', TaskItemConstraints.DescriptionMaxLength));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenDueDateIsInThePast()
    {
        var command = CreateCommand(dueDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenDueDateIsNull()
    {
        var command = CreateCommand(dueDate: null);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.DueDate);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenDueDateIsToday()
    {
        var command = CreateCommand(dueDate: DateOnly.FromDateTime(DateTime.UtcNow));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.DueDate);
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
    public void Validate_ShouldHaveError_WhenProjectIdIsEmpty()
    {
        var command = CreateCommand(projectId: Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ProjectId);
    }

    [Fact]
    public void Validate_ShouldNotHaveError_WhenAllParameterAreValid()
    {
        var command = CreateCommand(
            new string('a', TaskItemConstraints.TitleMaxLength),
            new string('b', TaskItemConstraints.DescriptionMaxLength),
            DateOnly.FromDateTime(DateTime.UtcNow),
            TaskItemPriority.High,
            Guid.NewGuid(),
            Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}