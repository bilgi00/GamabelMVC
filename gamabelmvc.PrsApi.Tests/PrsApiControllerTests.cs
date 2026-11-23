using gamabelmvc.Api.PRS;
using gamabelmvc.Controllers.PRS.Api;
using gamabelmvc.Services.PRS.Api;
using Microsoft.AspNetCore.Mvc;

namespace gamabelmvc.PrsApi.Tests;

public sealed class PrsApiControllerTests
{
    [Fact]
    public async Task Get_ReturnsPersonnelAndUsesUnifiedPrsRoute()
    {
        var personnel = new[]
        {
            new PrsApiPersonelResponse("P-1", "Ada", "Yilmaz", "Teknisyen", "IT")
        };
        var service = new FakePersonelDirectoryService(personnel);
        var controller = new PrsApiPersonellerController(service);

        var result = await controller.Get(CancellationToken.None);

        var actionResult = Assert.IsType<ActionResult<IReadOnlyList<PrsApiPersonelResponse>>>(result);
        var response = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Same(personnel, response.Value);
        Assert.Equal(
            "api/prs/personeller",
            Assert.Single(typeof(PrsApiPersonellerController)
                .GetCustomAttributes(typeof(RouteAttribute), inherit: false)
                .Cast<RouteAttribute>()).Template);
    }

    private sealed class FakePersonelDirectoryService(
        IReadOnlyList<PrsApiPersonelResponse> personnel) : IPrsApiPersonelDirectoryService
    {
        public Task<IReadOnlyList<PrsApiPersonelResponse>> GetActivePersonellerAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult(personnel);
    }
}
