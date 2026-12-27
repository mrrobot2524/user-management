

using FluentValidation;

namespace UserManagement.Application.Auth;

public sealed record LoginRequest(string Email, string Password, bool RememberMe);

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().WithMessage("Введите свой адрес электронной почты.");

        RuleFor(request => request.Password).Must(password => !string.IsNullOrEmpty(password)).WithMessage("Введите свой пароль.");
    }
}