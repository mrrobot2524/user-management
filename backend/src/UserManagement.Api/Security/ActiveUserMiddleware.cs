using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using UserManagement.Application.Abstractions;

namespace UserManagement.Api.Security;

internal sealed class ActiveUserMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserRepository users)
    {
        if (IsPublic(context) || await HasAccessAsync(context, users))
        {
            await next(context);
            return;
        }

        await context.SignOutAsync();
        await Results.Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: "Your session has ended. Please sign in.",
            extensions: new Dictionary<string, object?> { ["code"] = "session_ended" })
            .ExecuteAsync(context);
    }

    private static bool IsPublic(HttpContext context)
    {
        return context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null;
    }

    private static async Task<bool> HasAccessAsync(HttpContext context, IUserRepository users)
    {
        return context.User.Identity?.IsAuthenticated == true
            && await users.CanAccessAsync(context.User.GetUserId(), context.RequestAborted);
    }
}