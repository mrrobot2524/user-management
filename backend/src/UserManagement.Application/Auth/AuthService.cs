using ErrorOr;
using FluentValidation;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.Users;
using UserManagement.Domain.Users;

namespace UserManagement.Application.Auth;

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IConfirmationEmailQueue emailQueue,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator,
    TimeProvider clock)
{
    public async Task<ErrorOr<UserDto>> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var errors = registerValidator.GetErrors(request);
        if (errors.Count > 0)
        {
            return errors;
        }

        var token = ConfirmationToken.Create();
        var user = User.Register(
            request.Name,
            request.Email,
            passwordHasher.Hash(request.Password),
            ConfirmationToken.Hash(token),
            clock.GetUtcNow());

        if (!await users.TryAddAsync(user, cancellationToken))
        {
            return UserErrors.EmailTaken;
        }

        emailQueue.Enqueue(new ConfirmationEmail(user.Email, user.Name, token));
        return UserDto.From(user);
    }

        public async Task<ErrorOr<UserDto>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var errors = loginValidator.GetErrors(request);
        if (errors.Count > 0)
        {
            return errors;
        }

        var user = await users.FindByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return UserErrors.InvalidCredentials;
        }

        if (user.IsBlocked)
        {
            return UserErrors.Blocked;
        }

        user.RecordLogin(clock.GetUtcNow());
        await users.SaveChangesAsync(cancellationToken);
        return UserDto.From(user);
    }

        public async Task<ErrorOr<UserDto>> ConfirmEmailAsync(
        string? token,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return UserErrors.InvalidConfirmationToken;
        }

        var user = await users.FindByConfirmationTokenHashAsync(
            ConfirmationToken.Hash(token),
            cancellationToken);
        if (user is null)
        {
            return UserErrors.InvalidConfirmationToken;
        }

        user.ConfirmEmail(clock.GetUtcNow());
        await users.SaveChangesAsync(cancellationToken);
        return UserDto.From(user);
    }
}