using ErrorOr;
using UserManagement.Application.Abstractions;

namespace UserManagement.Application.Users;

public sealed class UserService(IUserRepository users)
{
    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken cancellationToken)
    {
        var list = await users.ListAsync(cancellationToken);
        return list.Select(UserDto.From).ToList();
    }

    public async Task<ErrorOr<UserDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(id, cancellationToken);
        return user is null ? UserErrors.NotFound : UserDto.From(user);
    }

    public async Task<ErrorOr<int>> BlockAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        return ids.Count == 0
            ? UserErrors.NothingSelected
            : await users.SetBlockedAsync(ids, isBlocked: true, cancellationToken);
    }

    public async Task<ErrorOr<int>> UnblockAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        return ids.Count == 0
            ? UserErrors.NothingSelected
            : await users.SetBlockedAsync(ids, isBlocked: false, cancellationToken);
    }

    public async Task<ErrorOr<int>> DeleteAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        return ids.Count == 0
            ? UserErrors.NothingSelected
            : await users.DeleteAsync(ids, cancellationToken);
    }

    public Task<int> DeleteUnverifiedAsync(CancellationToken cancellationToken)
    {
        return users.DeleteUnverifiedAsync(cancellationToken);
    }
}