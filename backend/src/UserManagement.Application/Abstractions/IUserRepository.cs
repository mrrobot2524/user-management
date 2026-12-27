using UserManagement.Domain.Users;

namespace UserManagement.Application.Abstractions;

public interface IUserRepository
{
    Task<bool> CanAccessAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User?> FindByConfirmationTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken);
    Task<bool> TryAddAsync(User user, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task<int> SetBlockedAsync(IReadOnlyCollection<Guid> ids, bool isBlocked, CancellationToken cancellationToken);
    Task<int> DeleteAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken);
}