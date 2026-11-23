using gamabelmvc.Api.PRS;
using gamabelmvc.Services.PRS.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gamabelmvc.Controllers.PRS.Api;

[ApiController]
[Authorize(
    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = "Admin")]
[Route("api/prs/users")]
public sealed class PrsApiUsersController(
    IPrsApiUserDirectoryService userDirectoryService) : ControllerBase
{
    /// <summary>List safe user-directory fields for administrators.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PrsApiDirectoryUserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<PrsApiDirectoryUserResponse>>> GetUsers(
        CancellationToken cancellationToken) =>
        Ok(await userDirectoryService.GetUsersAsync(cancellationToken));
}
