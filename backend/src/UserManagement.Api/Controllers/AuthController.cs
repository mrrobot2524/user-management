using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Api.Common;
using UserManagement.Api.Security;
using UserManagement.Application.Auth;
using UserManagement.Application.Users;

namespace UserManagement.Api.Controllers;

public sealed record ConfirmEmailRequest(string Token);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService auth, UserService users) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await auth.RegisterAsync(request, cancellationToken);
        return result.Match<ActionResult<UserDto>>(
            user => StatusCode(StatusCodes.Status201Created, user),
            errors => this.ToProblem(errors));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await auth.LoginAsync(request, cancellationToken);
        if (result.IsError)
        {
            return this.ToProblem(result.Errors);
        }

        await SignInAsync(result.Value.Id, request.RememberMe);
        return result.Value;
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("confirm-email")]
    public async Task<ActionResult<UserDto>> ConfirmEmail(
        ConfirmEmailRequest request,
        CancellationToken cancellationToken)
    {
        var result = await auth.ConfirmEmailAsync(request.Token, cancellationToken);
        return result.Match<ActionResult<UserDto>>(
            user => user,
            errors => this.ToProblem(errors));
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        var result = await users.GetAsync(User.GetUserId(), cancellationToken);
        return result.Match<ActionResult<UserDto>>(
            user => user,
            errors => this.ToProblem(errors));
    }

    private Task SignInAsync(Guid userId, bool rememberMe)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return HttpContext.SignInAsync(
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = rememberMe });
    }
}