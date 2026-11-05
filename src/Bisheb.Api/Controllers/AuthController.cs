using System.Security.Claims;
using Bisheb.Infrastructure.Auth;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bisheb.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("signup")]
    public async Task<IActionResult> SignUp(SignUpRequest request, CancellationToken cancellationToken)
    {
        UserSummary user;
        try
        {
            user = await _mediator.Send(
                new SignUpCommand { Email = request.Email, Password = request.Password, FullName = request.FullName },
                cancellationToken);
        }
        catch (ArgumentException ex)
        {
            return ValidationProblem(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        await SignInWithCookieAsync(user);
        return Ok(user);
    }

    [HttpPost("signin")]
    public async Task<IActionResult> SignIn(SignInRequest request, CancellationToken cancellationToken)
    {
        UserSummary user;
        try
        {
            user = await _mediator.Send(new SignInCommand { Email = request.Email, Password = request.Password }, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        await SignInWithCookieAsync(user);
        return Ok(user);
    }

    [HttpPost("signout")]
    public async Task<IActionResult> SignOutSession()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _mediator.Send(new GetCurrentUserQuery { UserId = userId }, cancellationToken);
        return user is null ? Unauthorized() : Ok(user);
    }

    private async Task SignInWithCookieAsync(UserSummary user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}

public record SignUpRequest(string Email, string Password, string FullName);

public record SignInRequest(string Email, string Password);
