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
[Route("api/prs/birimler")]
public sealed class PrsApiBirimlerController(
    IPrsApiBirimDirectoryService birimDirectoryService) : ControllerBase
{
    /// <summary>Read units from the server's MyConnection database.</summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType<IReadOnlyList<PrsApiBirimResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<PrsApiBirimResponse>>> Get(
        CancellationToken cancellationToken) =>
        Ok(await birimDirectoryService.GetBirimlerAsync(cancellationToken));
}
