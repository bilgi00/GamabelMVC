using System.Globalization;
using ClosedXML.Excel;
using gamabelmvc.Models.StokSayim;

namespace gamabelmvc.Services.StokSayim;

public sealed class StokSayimRaporExcelService : IStokSayimRaporExcelService
{
    private const int KolonSayisi = 10;
    private const int IlkVeriSatiri = 7;
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    // .frx (Reports/StokSayim/StokSayim.Yatay.frx) kolonlarıyla birebir aynı sıra ve başlıklar.
    private static readonly (string Baslik, int Genislik)[] Kolonlar =
    [
        ("No", 6),
        ("Stok kodu", 16),
        ("Barkod", 20),
        ("Ürün adı", 42),
        ("Giren", 12),
        ("Çıkan", 12),
        ("Kalan", 12),
        ("Sayım", 12),
        ("Fark", 12),
        ("Birim", 10)
    ];

    public byte[] Olustur(SayimRaporViewModel model, string kullanici)
    {
        ArgumentNullException.ThrowIfNull(model);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Stok Sayım Raporu");

        BaslikBlogunuYaz(worksheet, model, kullanici);
        KolonBasliklariniYaz(worksheet);

        var sonVeriSatiri = VeriSatirlariniYaz(worksheet, model.Satirlar);
        var toplamSatiri = sonVeriSatiri + 1;
        ToplamSatiriniYaz(worksheet, sonVeriSatiri, toplamSatiri);
        DipnotuYaz(worksheet, toplamSatiri + 1);

        worksheet.SheetView.FreezeRows(IlkVeriSatiri - 1);
        worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        worksheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        worksheet.PageSetup.FitToPages(1, 0);
        worksheet.PageSetup.PrintAreas.Add(1, 1, toplamSatiri, KolonSayisi);

        if (sonVeriSatiri > IlkVeriSatiri)
            worksheet.Range(IlkVeriSatiri, 1, sonVeriSatiri, KolonSayisi).SetAutoFilter();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void BaslikBlogunuYaz(IXLWorksheet worksheet, SayimRaporViewModel model, string kullanici)
    {
        worksheet.Cell(1, 1).Value = "GAMABEL YATIRIM LTD";
        worksheet.Cell(2, 1).Value = "STOK SAYIM RAPORU";
        worksheet.Cell(3, 1).Value =
            $"Sayım: {model.SayimAdi}    |    Durum: {model.Durum}    |    Sayım No: {model.SayimId}";
        worksheet.Cell(4, 1).Value =
            $"Tarih: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", Tr)}    |    " +
            $"Oluşturan: {kullanici}    |    " +
            $"Ürün: {model.Satirlar.Count} · Sayılan: {model.Satirlar.Count(satir => satir.SayildiMi)}";

        for (var satir = 1; satir <= 4; satir++)
            worksheet.Range(satir, 1, satir, KolonSayisi).Merge();

        worksheet.Cell(1, 1).Style.Font.FontSize = 11;
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(2, 1).Style.Font.FontSize = 14;
        worksheet.Cell(2, 1).Style.Font.Bold = true;
        worksheet.Cell(3, 1).Style.Font.FontSize = 9;
        worksheet.Cell(4, 1).Style.Font.FontSize = 9;

        var blok = worksheet.Range(1, 1, 4, KolonSayisi);
        blok.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        blok.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        blok.Style.Alignment.WrapText = false;
    }

    private static void KolonBasliklariniYaz(IXLWorksheet worksheet)
    {
        for (var i = 0; i < Kolonlar.Length; i++)
        {
            worksheet.Cell(IlkVeriSatiri, i + 1).Value = Kolonlar[i].Baslik;
            worksheet.Column(i + 1).Width = Kolonlar[i].Genislik;
        }

        var basliklar = worksheet.Range(IlkVeriSatiri, 1, IlkVeriSatiri, KolonSayisi);
        basliklar.Style.Font.Bold = true;
        basliklar.Style.Font.FontColor = XLColor.White;
        basliklar.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 58, 138);
        basliklar.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        basliklar.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        KenarlikVer(basliklar);

        // Stok kodu ve barkod metin olarak korunur (bilimsel gösterime düşmesin).
        worksheet.Columns(2, 3).Style.NumberFormat.Format = "@";
    }

    private static int VeriSatirlariniYaz(
        IXLWorksheet worksheet,
        IReadOnlyList<SayimRaporSatiriViewModel> satirlar)
    {
        var sonSatir = IlkVeriSatiri;

        for (var i = 0; i < satirlar.Count; i++)
        {
            var satir = satirlar[i];
                        var hedef = IlkVeriSatiri + 1 + i;

            worksheet.Cell(hedef, 1).Value = i + 1;
            worksheet.Cell(hedef, 2).Value = satir.StokKodu ?? string.Empty;
            worksheet.Cell(hedef, 3).Value = satir.Barkod ?? string.Empty;
            worksheet.Cell(hedef, 4).Value = satir.UrunAdi;
            SayiYaz(worksheet.Cell(hedef, 5), satir.GirenMiktar);
            SayiYaz(worksheet.Cell(hedef, 6), satir.CikanMiktar);
            SayiYaz(worksheet.Cell(hedef, 7), satir.KalanMiktar);
            SayiYaz(worksheet.Cell(hedef, 8), satir.SayimMiktari);
            SayiYaz(worksheet.Cell(hedef, 9), satir.Fark);
            worksheet.Cell(hedef, 10).Value = satir.Birim ?? string.Empty;

            sonSatir = hedef;
        }

        if (sonSatir > IlkVeriSatiri)
        {
            var veri = worksheet.Range(IlkVeriSatiri + 1, 1, sonSatir, KolonSayisi);
            KenarlikVer(veri);
            veri.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            worksheet.Range(IlkVeriSatiri + 1, 5, sonSatir, 9)
                .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            worksheet.Range(IlkVeriSatiri + 1, 1, sonSatir, 1)
                .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Range(IlkVeriSatiri + 1, 10, sonSatir, 10)
                .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        return sonSatir;
    }

    private static void ToplamSatiriniYaz(IXLWorksheet worksheet, int sonVeriSatiri, int toplamSatiri)
    {
        var etiket = worksheet.Range(toplamSatiri, 1, toplamSatiri, 4);
        etiket.Merge();
        etiket.Value = "GENEL TOPLAM";
        etiket.Style.Font.Bold = true;
        etiket.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        etiket.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        // Toplam satırı formüllü: veri aralığı boşsa 0 yazılır.
        var toplamKolonlari = new[] { 5, 6, 7, 8, 9 };
        foreach (var kolon in toplamKolonlari)
        {
            var hucre = worksheet.Cell(toplamSatiri, kolon);
            hucre.FormulaA1 = sonVeriSatiri > IlkVeriSatiri
                        ? $"SUM({KolonHarfi(kolon)}{IlkVeriSatiri + 1}:{KolonHarfi(kolon)}{sonVeriSatiri})"
                : "0";
            hucre.Style.Font.Bold = true;
            hucre.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            hucre.Style.NumberFormat.Format = "#,##0.000";
        }

        var toplamAraligi = worksheet.Range(toplamSatiri, 1, toplamSatiri, KolonSayisi);
        toplamAraligi.Style.Fill.BackgroundColor = XLColor.FromArgb(229, 231, 235);
        KenarlikVer(toplamAraligi);
    }

    private static void DipnotuYaz(IXLWorksheet worksheet, int satir)
    {
        var dipnot = worksheet.Cell(satir, 1);
        dipnot.Value = "Fark = Sayım miktarı - Kalan miktar";
        dipnot.Style.Font.FontSize = 8;
        dipnot.Style.Font.Italic = true;
    }

    private static void SayiYaz(IXLCell hucre, decimal? deger)
    {
        if (deger.HasValue)
            hucre.Value = deger.Value;
        hucre.Style.NumberFormat.Format = "#,##0.000";
    }

    private static void KenarlikVer(IXLRange range)
    {
        range.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        range.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        range.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        range.Style.Border.RightBorder = XLBorderStyleValues.Thin;
    }

        /// <summary>1 tabanlı sütun indeksini Excel sütun harfine çevirir (1 → A, 27 → AA).</summary>
        private static string KolonHarfi(int kolon)
        {
            var harf = string.Empty;
            while (kolon > 0)
            {
                var mod = (kolon - 1) % 26;
                harf = (char)('A' + mod) + harf;
                kolon = (kolon - 1) / 26;
            }

            return harf;
        }
}