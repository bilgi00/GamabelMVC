using gamabelmvc.Api.PRS;
using gamabelmvc.Services.PRS.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gamabelmvc.Controllers.PRS.Api;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/prs")]
public sealed class PrsApiStockCountsController(IPrsApiStockCountService inventoryService) : ControllerBase
{
    /// <summary>Read stock-count sessions.</summary>
    [HttpGet("counts")]
    [ProducesResponseType<IReadOnlyList<PrsApiCountResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PrsApiCountResponse>>> GetCounts(
        CancellationToken cancellationToken) =>
        Ok(await inventoryService.GetCountsAsync(cancellationToken));

    /// <summary>Read active products in the catalog.</summary>
    [HttpGet("products")]
    [ProducesResponseType<IReadOnlyList<PrsApiProductResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PrsApiProductResponse>>> GetProducts(
        CancellationToken cancellationToken) =>
        Ok(await inventoryService.GetProductsAsync(cancellationToken));

    /// <summary>Read system-stock rows for a stock-count session.</summary>
    [HttpGet("counts/{id:int}/system-stock")]
    [ProducesResponseType<IReadOnlyList<PrsApiSystemStockResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PrsApiSystemStockResponse>>> GetSystemStock(
        int id,
        CancellationToken cancellationToken)
    {
        var stock = await inventoryService.GetSystemStockAsync(id, cancellationToken);
        return stock == null
            ? Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Count not found",
                detail: "The requested stock-count session does not exist.")
            : Ok(stock);
    }

    /// <summary>Read non-cancelled movements for a stock-count session.</summary>
    [HttpGet("counts/{id:int}/movements")]
    [ProducesResponseType<IReadOnlyList<PrsApiMovementResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PrsApiMovementResponse>>> GetMovements(
        int id,
        CancellationToken cancellationToken)
    {
        var movements = await inventoryService.GetMovementsAsync(id, cancellationToken);
        return movements == null
            ? Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Count not found",
                detail: "The requested stock-count session does not exist.")
            : Ok(movements);
    }
}
