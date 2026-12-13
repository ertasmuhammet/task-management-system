using TaskManagementSystem.Domain.Constants;
using FluentValidation;

namespace TaskManagementSystem.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandValidator
    : AbstractValidator<CreateUserCommand>
{
    private static readonly string[] AllowedRoles =
    [RoleNames.Admin, RoleNames.User];

    public CreateUserCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .MaximumLength(UserConstraints.UserNameMaxLength);

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(UserConstraints.FirstNameMaxLength);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(UserConstraints.LastNameMaxLength);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(UserConstraints.EmailMaxLength);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(UserConstraints.PhoneNumberMaxLength)
            .When(x => x.PhoneNumber is not null);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(UserConstraints.PasswordMinLength);

        RuleFor(x => x.RoleName)
            .NotEmpty()
            .Must(roleName =>
                AllowedRoles.Contains(
                    roleName,
                    StringComparer.OrdinalIgnoreCase))
            .WithMessage(
                "Rol yalnızca Admin veya User olabilir.");
    }
}