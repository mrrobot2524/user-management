namespace UserManagement.Domain.Users;

public sealed class User
{
    private User()
    {
    }

    public Guid Id {get; private set;}
    public string Name {get; private set;} = null!;
    public string Email {get; private set;} = null!;
    public string PasswordHash {get; private set;} = null!;
    public string EmailConfirmationTokenHash { get; private set; } = null!;
    public DateTimeOffset CreatedAt {get; private set;}
    public DateTimeOffset? LastLoginAt {get; private set;}
    public DateTimeOffset? EmailConfirmedAt {get; private set;}
    public bool IsBlocked {get; private set;}

    public UserStatus Status
    {
        get
        {
            if (IsBlocked)
            {
                return UserStatus.Blocked;
            }
            return EmailConfirmedAt is null ? UserStatus.Unverified : UserStatus.Active;
        }
    }

    public static User Register(string name, string email, string passwordHash, string emailConfirmationTokenHash, DateTimeOffset now)
    {
        return new User
        {
            Id = Guid.CreateVersion7(now),
            Name = name.Trim(),
            Email = email.Trim(),
            PasswordHash = passwordHash,
            EmailConfirmationTokenHash = emailConfirmationTokenHash,
            CreatedAt = now
        };
    }

    public void ConfirmEmail(DateTimeOffset now)
    {
        EmailConfirmedAt ??= now;
    }

    public void RecordLogin(DateTimeOffset now)
    {
        LastLoginAt = now;
    }
}