using FluentValidation;

namespace TaskManagementSystem.Application.Features.Authentication.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Email alanı zorunludur.")
            .EmailAddress()
            .WithMessage("Geçerli bir email adresi girilmelidir.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre alanı zorunludur.");
    }
}