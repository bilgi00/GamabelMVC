using gamabelmvc.Models.StokSayim;

namespace gamabelmvc.Services.StokSayim;

/// <summary>
/// Stok sayım raporunun Excel (.xlsx) çıktısını üretir.
/// Düzen C#'ta yaşar; .frx şablonu değişirse kolonlar burada elle eşitlenmelidir
/// (docs/fastreport/STANDART.md Bölüm 12).
/// </summary>
public interface IStokSayimRaporExcelService
{
    byte[] Olustur(SayimRaporViewModel model, string kullanici);
}