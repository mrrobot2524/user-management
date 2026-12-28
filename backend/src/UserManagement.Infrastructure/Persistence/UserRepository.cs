using Microsoft.EntityFrameworkCore;
using Npgsql;
using UserManagement.Application.Abstractions;
using UserManagement.Domain.Users;
using UserManagement.Infrastructure.Persistence.Configurations;

namespace UserManagement.Infrastructure.Persistence;

internal sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<bool> CanAccessAsync(Guid id, CancellationToken cancellationToken)
    {
        return db.Users.AnyAsync(user => user.Id == id && !user.IsBlocked, cancellationToken);
    }

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return db.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return db.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public Task<User?> FindByConfirmationTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken)
    {
        return db.Users.SingleOrDefaultAsync(
            user => user.EmailConfirmationTokenHash == tokenHash,
            cancellationToken);
    }

    public async Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking().OrderBy(user => user.LastLoginAt == null).ThenByDescending(user => user.LastLoginAt).ThenByDescending(user => user.CreatedAt).ToListAsync(cancellationToken);
    }

        public async Task<bool> TryAddAsync(User user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsDuplicateEmail(exception))
        {
            db.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return db.SaveChangesAsync(cancellationToken);
    }

    private static bool IsDuplicateEmail(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: UserConfiguration.UniqueEmailIndex
        };
    }

        public Task<int> SetBlockedAsync(
        IReadOnlyCollection<Guid> ids,
        bool isBlocked,
        CancellationToken cancellationToken)
    {
        return db.Users
            .Where(user => ids.Contains(user.Id) && user.IsBlocked != isBlocked)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(user => user.IsBlocked, isBlocked),
                cancellationToken);
    }

    public Task<int> DeleteAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        return db.Users
            .Where(user => ids.Contains(user.Id))
            .ExecuteDeleteAsync(cancellationToken);
    }

    public Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken)
    {
        return db.Users
            .Where(user => user.EmailConfirmedAt == null && !user.IsBlocked)
            .ExecuteDeleteAsync(cancellationToken);
    }
}