using gamabelmvc.Api.PRS;
using gamabelmvc.Services.PRS.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace gamabelmvc.Controllers.PRS.Api;

[ApiController]
[Route("api/prs/auth")]
public sealed class PrsApiAuthController(IPrsApiAuthService authService) : ControllerBase
{
    /// <summary>Authenticate an active user and issue a short-lived bearer token.</summary>
    [AllowAnonymous]
    [EnableRateLimiting("PrsApiLogin")]
    [HttpPost("login")]
    [ProducesResponseType<PrsApiLoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<PrsApiLoginResponse>> Login(
        PrsApiLoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);
        return result == null
            ? Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid credentials",
                detail: "The username or password is incorrect.")
            : Ok(result);
    }
}
