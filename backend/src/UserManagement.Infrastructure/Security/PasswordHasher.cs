using Microsoft.AspNetCore.Identity;
using UserManagement.Application.Abstractions;

namespace UserManagement.Infrastructure.Security;

internal sealed class PasswordHasher : IPasswordHasher
{
    private static readonly object NoUser = new();

    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(NoUser, password);
    }

    public bool Verify(string password, string passwordHash)
    {
        return _hasher.VerifyHashedPassword(NoUser, passwordHash, password)
            != PasswordVerificationResult.Failed;
    }
}