

using FluentValidation;

namespace UserManagement.Application.Auth;

public sealed record RegisterRequest(string Name, string Email, string Password);

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().WithMessage("Введите ваше имя.").MaximumLength(100).WithMessage("Название слишком длинное.");

        RuleFor(request => request.Email).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Введите свой адрес электронной почты.").MaximumLength(254).WithMessage("Электронное письмо слишком длинное.").EmailAddress().WithMessage("Введите действительный адрес электронной почты.");

        RuleFor(request => request.Password).Must(password => !string.IsNullOrEmpty(password)).WithMessage("Введите пароль.");
    }
}