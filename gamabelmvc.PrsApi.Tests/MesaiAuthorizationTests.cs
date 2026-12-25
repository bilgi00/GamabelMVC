using gamabelmvc.Controllers.PRS;
using gamabelmvc.Services.Raporlama;
using Microsoft.AspNetCore.Authorization;

namespace gamabelmvc.PrsApi.Tests;

public sealed class MesaiAuthorizationTests
{
    [Fact]
    public void MesaiController_RequiresMesaiMenuPolicy()
    {
        var authorize = Assert.Single(
            typeof(MesaiController)
                .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false)
                .Cast<AuthorizeAttribute>());

        Assert.Equal("PrsMenuMesai", authorize.Policy);
    }

    [Fact]
    public void MesaiReport_UsesMesaiMenuPolicy()
    {
        Assert.Equal("PrsMenuMesai", RaporKaydi.Mesai.YetkiPolitikasi);
    }

    [Theory]
    [InlineData(nameof(MesaiController.MesaiOdemesi))]
    [InlineData(nameof(MesaiController.GetMesaiOdemeleri))]
    public void MesaiPaymentActions_RequireAdminPolicy(string actionName)
    {
        var method = typeof(MesaiController).GetMethod(actionName);
        Assert.NotNull(method);

        var authorize = Assert.Single(
            method.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: false)
                .Cast<AuthorizeAttribute>());

        Assert.Equal("PrsAdmin", authorize.Policy);
    }
}
