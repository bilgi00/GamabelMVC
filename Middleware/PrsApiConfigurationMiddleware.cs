using System.Text.Json;
using gamabelmvc.Services.PRS.Api;
using Microsoft.AspNetCore.Mvc;

namespace gamabelmvc.Middleware;

public sealed class PrsApiConfigurationMiddleware(
    RequestDelegate next,
    IConfiguration configuration,
    ILogger<PrsApiConfigurationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var isPrsApiRequest = context.Request.Path.StartsWithSegments("/api/prs");
        var isHealthRequest =
            isPrsApiRequest && context.Request.Path.StartsWithSegments("/api/prs/health");
        if (isPrsApiRequest && !isHealthRequest
            && !PrsApiJwtSettings.HasValidSigningKey(configuration))
        {
            logger.LogError(
                "API request rejected because the PRS API JWT signing key is missing or shorter than 32 UTF-8 bytes.");
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/problem+json";
            await JsonSerializer.SerializeAsync(
                context.Response.Body,
                new ProblemDetails
                {
                    Status = StatusCodes.Status503ServiceUnavailable,
                    Title = "Service Unavailable",
                    Detail = "The PRS API is not configured."
                },
                new JsonSerializerOptions(JsonSerializerDefaults.Web),
                context.RequestAborted);
            return;
        }

        await next(context);
    }
}
