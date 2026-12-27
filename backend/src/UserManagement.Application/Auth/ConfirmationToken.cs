

using System.Security.Cryptography;
using System.Text;

namespace UserManagement.Application.Auth;

internal static class ConfirmationToken
{
    public static string Create()
    {
        return RandomNumberGenerator.GetHexString(64, lowercase: true);
    }

    public static string Hash(string token)
    {
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}