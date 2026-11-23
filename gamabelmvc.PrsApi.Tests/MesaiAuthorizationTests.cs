using gamabelmvc.Controllers.PRS;
using gamabelmvc.Services.Raporlama;
using Microsoft.AspNetCore.Authorization;

namespace gamabelmvc.PrsApi.Tests;

public sealed class MesaiAuthorizationTests
{
    [Fact]
    public void MesaiController_RequiresAdminPolicy()
    {
        var authorize = Assert.Single(
            typeof(MesaiController)
                .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false)
                .Cast<AuthorizeAttribute>());

        Assert.Equal("PrsAdmin", authorize.Policy);
    }

    [Fact]
    public void MesaiReport_UsesAdminPolicy()
    {
        Assert.Equal("PrsAdmin", RaporKaydi.Mesai.YetkiPolitikasi);
    }
}
