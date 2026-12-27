using UserManagement.Domain.Users;

namespace UserManagement.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Name,
    string Email,
    UserStatus Status,
    DateTimeOffset? LastLoginAt,
    DateTimeOffset CreatedAt)
{
    public static UserDto From(User user)
    {
        return new UserDto(
            user.Id,
            user.Name,
            user.Email,
            user.Status,
            user.LastLoginAt,
            user.CreatedAt);
    }
}
