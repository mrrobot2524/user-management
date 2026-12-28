using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Api.Common;
using UserManagement.Application.Users;

namespace UserManagement.Api.Controllers;

public sealed record UserIdsRequest(IReadOnlyCollection<Guid>? Ids);

public sealed record AffectedResponse(int Affected);

[ApiController]
[Route("api/users")]
public sealed class UsersController(UserService users) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<UserDto>> List(CancellationToken cancellationToken)
    {
        return users.ListAsync(cancellationToken);
    }

    [HttpPost("block")]
    public async Task<ActionResult<AffectedResponse>> Block(
        UserIdsRequest request,
        CancellationToken cancellationToken)
    {
        return ToResponse(await users.BlockAsync(request.Ids ?? [], cancellationToken));
    }

    [HttpPost("unblock")]
    public async Task<ActionResult<AffectedResponse>> Unblock(
        UserIdsRequest request,
        CancellationToken cancellationToken)
    {
        return ToResponse(await users.UnblockAsync(request.Ids ?? [], cancellationToken));
    }

    [HttpPost("delete")]
    public async Task<ActionResult<AffectedResponse>> Delete(
        UserIdsRequest request,
        CancellationToken cancellationToken)
    {
        return ToResponse(await users.DeleteAsync(request.Ids ?? [], cancellationToken));
    }

    [HttpPost("delete-unverified")]
    public async Task<AffectedResponse> DeleteUnverified(CancellationToken cancellationToken)
    {
        return new AffectedResponse(await users.DeleteUnverifiedAsync(cancellationToken));
    }

    private ActionResult<AffectedResponse> ToResponse(ErrorOr<int> result)
    {
        return result.Match<ActionResult<AffectedResponse>>(
            affected => new AffectedResponse(affected),
            errors => this.ToProblem(errors));
    }
}