using ClosedXML.Excel;
using gamabelmvc.Models.StokSayim;
using gamabelmvc.Services.StokSayim;

namespace gamabelmvc.PrsApi.Tests;

public sealed class StokSayimRaporExcelServiceTests
{
    private readonly StokSayimRaporExcelService _service = new();

    [Fact]
    public void Olustur_RaporSatirlariniVeGenelToplamiYazar()
    {
        var model = RaporOlustur(
            new SayimRaporSatiriViewModel
            {
                StokKodu = "STK-1",
                Barkod = "8690000000011",
                UrunAdi = "Test Ürünü",
                GirenMiktar = 10m,
                CikanMiktar = 2m,
                KalanMiktar = 8m,
                SayimMiktari = 7.5m,
                Birim = "Adet",
                SayildiMi = true
            },
            new SayimRaporSatiriViewModel
            {
                StokKodu = "STK-2",
                UrunAdi = "Sayılmayan Ürün",
                KalanMiktar = 5m,
                SayimMiktari = 0m,
                Birim = "Kg",
                SayildiMi = false
            });

        var bytes = _service.Olustur(model, "test-kullanici");

        Assert.NotEmpty(bytes);

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet("Stok Sayım Raporu");

        Assert.Contains("STOK SAYIM RAPORU", SheetMetni(sheet));
        Assert.Contains("Deneme Sayımı", SheetMetni(sheet));
        Assert.Contains("test-kullanici", SheetMetni(sheet));

        Assert.Equal("Stok kodu", sheet.Cell(7, 2).GetString());
        Assert.Equal("STK-1", sheet.Cell(8, 2).GetString());
        Assert.Equal("Test Ürünü", sheet.Cell(8, 4).GetString());
        Assert.Equal(7.5d, sheet.Cell(8, 8).GetDouble());
        Assert.Equal("STK-2", sheet.Cell(9, 2).GetString());

        var toplamSatiri = 10;
        Assert.Equal("GENEL TOPLAM", sheet.Cell(toplamSatiri, 1).GetString());
        Assert.Equal("SUM(E8:E9)", sheet.Cell(toplamSatiri, 5).FormulaA1);
        Assert.Equal("SUM(H8:H9)", sheet.Cell(toplamSatiri, 8).FormulaA1);
    }

    [Fact]
    public void Olustur_SatirYoksaSifirToplamYazar()
    {
        var bytes = _service.Olustur(RaporOlustur(), "test-kullanici");

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet("Stok Sayım Raporu");

        Assert.Equal("GENEL TOPLAM", sheet.Cell(8, 1).GetString());
        Assert.Equal("0", sheet.Cell(8, 5).FormulaA1);
    }

    private static SayimRaporViewModel RaporOlustur(params SayimRaporSatiriViewModel[] satirlar) =>
        new()
        {
            SayimId = 42,
            SayimAdi = "Deneme Sayımı",
            Durum = "Açık",
            Satirlar = satirlar
        };

    private static string SheetMetni(IXLWorksheet sheet) =>
        string.Join(
            "\n",
            sheet.CellsUsed().Select(cell => cell.GetString()));
}