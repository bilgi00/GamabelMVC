using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using gamabelmvc.Models.PRS;
using gamabelmvc.Services;
using gamabelmvc.Services.Raporlama;
using MySqlConnector;

namespace gamabelmvc.Controllers.PRS;

[Authorize(Policy = "PrsMenuPuantaj")]
public class PuantajIsciController : Controller
{
    private readonly DbConnectionFactory _dbFactory;
    private readonly IRaporServisi _raporServisi;

    public PuantajIsciController(DbConnectionFactory dbFactory, IRaporServisi raporServisi)
    {
        _dbFactory = dbFactory;
        _raporServisi = raporServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? yil = null, int? ay = null, string? birim = null)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return RedirectToAction("Login", "Account");

        var secilenYil = yil ?? DateTime.Now.Year;
        var secilenAy = ay ?? DateTime.Now.Month;
        if (secilenYil < 1 || secilenAy is < 1 or > 12)
            return BadRequest("Geçersiz yıl veya ay.");

        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var kullaniciBirim = HttpContext.Session.GetString("Birim") ?? "";

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);

        var birimler = new List<string>();
        if (rol == "admin")
        {
            await using var cmd = new MySqlCommand(
                "SELECT birim_adi FROM birimler WHERE NULLIF(TRIM(birim_adi), '') IS NOT NULL ORDER BY birim_adi",
                conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                birimler.Add(reader.GetString(0));
        }
        else if (!string.IsNullOrWhiteSpace(kullaniciBirim))
        {
            birimler.Add(kullaniciBirim);
        }

        if (rol != "admin" && !string.IsNullOrWhiteSpace(kullaniciBirim))
            birim = kullaniciBirim;
        if (string.IsNullOrWhiteSpace(birim) && birimler.Count > 0)
            birim = birimler[0];

        ViewBag.Birimler = birimler;
        ViewBag.SecilenBirim = birim ?? "";
        ViewBag.SecilenYil = secilenYil;
        ViewBag.SecilenAy = secilenAy;
        ViewBag.GunSayisi = DateTime.DaysInMonth(secilenYil, secilenAy);
        ViewBag.AyKilitli = await AyKilitKontrol.KilitliMiAsync(conn, secilenYil, secilenAy);
        ViewBag.Rol = rol;
        ViewBag.KullaniciBirim = kullaniciBirim;
        return View("~/Views/PRS/Puantaj/Isci.cshtml");
    }

    [HttpGet]
    public async Task<IActionResult> GetPersoneller(string? birim)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();

        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var kullaniciBirim = HttpContext.Session.GetString("Birim") ?? "";
        if (rol != "admin" && !string.IsNullOrWhiteSpace(kullaniciBirim))
            birim = kullaniciBirim;

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await using var cmd = new MySqlCommand(
            @"SELECT per_no, ad, soyad, birim_adi, per_statu
              FROM personeller
              WHERE aktif_mi = 1
                AND (@Birim = '' OR @Birim = 'all' OR birim_adi = @Birim)
              ORDER BY birim_adi, ad, soyad",
            conn);
        cmd.Parameters.AddWithValue("@Birim", birim ?? "");

        var personeller = new List<object>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var statu = reader.IsDBNull(4) ? "" : reader.GetString(4);
            if (!IsPartTimeWorkerStatus(statu))
                continue;

            personeller.Add(new
            {
                personelId = reader.GetString(0),
                ad = reader.IsDBNull(1) ? "" : reader.GetString(1),
                soyad = reader.IsDBNull(2) ? "" : reader.GetString(2),
                birim = reader.IsDBNull(3) ? "" : reader.GetString(3),
                statu
            });
        }

        return Json(personeller);
    }

    [HttpGet]
    public async Task<IActionResult> GetKayitlar(int yil, int ay, string? birim)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (yil < 1 || ay is < 1 or > 12)
            return BadRequest(new { hata = "Geçersiz yıl veya ay." });

        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var kullaniciBirim = HttpContext.Session.GetString("Birim") ?? "";
        if (rol != "admin" && !string.IsNullOrWhiteSpace(kullaniciBirim))
            birim = kullaniciBirim;

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);

        await using var cmd = new MySqlCommand(
            @"SELECT k.personel_id, k.gun, k.baslangic_saati, k.bitis_saati, k.aciklama, p.per_statu
              FROM puantaj_isci_kayitlari k
              INNER JOIN personeller p ON p.per_no = k.personel_id
              WHERE k.yil = @Yil AND k.ay = @Ay AND p.aktif_mi = 1
                AND (@Birim = '' OR @Birim = 'all' OR p.birim_adi = @Birim)",
            conn);
        cmd.Parameters.AddWithValue("@Yil", yil);
        cmd.Parameters.AddWithValue("@Ay", ay);
        cmd.Parameters.AddWithValue("@Birim", birim ?? "");

        var kayitlar = new List<object>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var statu = reader.IsDBNull(5) ? "" : reader.GetString(5);
            if (!IsPartTimeWorkerStatus(statu))
                continue;

            kayitlar.Add(new
            {
                personelId = reader.GetString(0),
                gun = reader.GetInt32(1),
                baslangic = FormatTime(reader.GetValue(2)),
                bitis = FormatTime(reader.GetValue(3)),
                aciklama = reader.IsDBNull(4) ? "" : reader.GetString(4)
            });
        }

        return Json(kayitlar);
    }

    [HttpPost]
    public async Task<IActionResult> Kaydet([FromBody] PuantajIsciKayitModel model)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (model == null || string.IsNullOrWhiteSpace(model.PersonelId))
            return BadRequest(new { basarili = false, mesaj = "Geçersiz personel." });
        if (model.Yil < 1 || model.Ay is < 1 or > 12 ||
            model.Gun < 1 || model.Gun > DateTime.DaysInMonth(model.Yil, model.Ay))
            return BadRequest(new { basarili = false, mesaj = "Geçersiz tarih." });
        if (!TryParseTime(model.BaslangicSaati, out var baslangic) ||
            !TryParseTime(model.BitisSaati, out var bitis))
            return BadRequest(new { basarili = false, mesaj = "Başlangıç ve bitiş saatleri zorunludur." });
        if (bitis <= baslangic)
            return BadRequest(new { basarili = false, mesaj = "Bitiş saati başlangıç saatinden sonra olmalıdır." });

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);
        if (await AyKilitKontrol.KilitliMiAsync(conn, model.Yil, model.Ay))
            return Conflict(new { basarili = false, mesaj = "Bu ay kilitlidir. İşçi puantaj kaydı yapılamaz." });

        await using var accessCmd = new MySqlCommand(
            @"SELECT per_statu, birim_adi FROM personeller
              WHERE per_no = @PersonelId AND aktif_mi = 1 LIMIT 1",
            conn);
        accessCmd.Parameters.AddWithValue("@PersonelId", model.PersonelId);
        await using var reader = await accessCmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return BadRequest(new { basarili = false, mesaj = "Personel bulunamadı veya pasif." });

        var statu = reader.IsDBNull(0) ? "" : reader.GetString(0);
        var personelBirim = reader.IsDBNull(1) ? "" : reader.GetString(1);
        if (!IsPartTimeWorkerStatus(statu))
            return BadRequest(new { basarili = false, mesaj = "Yalnızca Part Time İşçi statüsündeki personeller kaydedilebilir." });

        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var kullaniciBirim = HttpContext.Session.GetString("Birim") ?? "";
        if (rol != "admin" && !string.IsNullOrWhiteSpace(kullaniciBirim) &&
            !personelBirim.Equals(kullaniciBirim, StringComparison.OrdinalIgnoreCase))
            return StatusCode(403, new { basarili = false, mesaj = "Bu birimin işçi kaydını değiştirme yetkiniz yok." });

        await reader.CloseAsync();

        await using var upsert = new MySqlCommand(
            @"INSERT INTO puantaj_isci_kayitlari
              (personel_id, yil, ay, gun, baslangic_saati, bitis_saati, aciklama)
              VALUES (@PersonelId, @Yil, @Ay, @Gun, @Baslangic, @Bitis, @Aciklama)
              ON DUPLICATE KEY UPDATE baslangic_saati = @Baslangic,
                  bitis_saati = @Bitis, aciklama = @Aciklama",
            conn);
        upsert.Parameters.AddWithValue("@PersonelId", model.PersonelId);
        upsert.Parameters.AddWithValue("@Yil", model.Yil);
        upsert.Parameters.AddWithValue("@Ay", model.Ay);
        upsert.Parameters.AddWithValue("@Gun", model.Gun);
        upsert.Parameters.AddWithValue("@Baslangic", baslangic.ToString(@"hh\:mm\:ss"));
        upsert.Parameters.AddWithValue("@Bitis", bitis.ToString(@"hh\:mm\:ss"));
        upsert.Parameters.AddWithValue("@Aciklama", model.Aciklama?.Trim() ?? "");
        await upsert.ExecuteNonQueryAsync();

        return Json(new { basarili = true, mesaj = "İşçi çalışma saati kaydedildi." });
    }

    [HttpPost]
    public async Task<IActionResult> Sil([FromBody] PuantajIsciKayitModel model)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (model == null || string.IsNullOrWhiteSpace(model.PersonelId))
            return BadRequest(new { basarili = false, mesaj = "Geçersiz personel." });

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);
        if (await AyKilitKontrol.KilitliMiAsync(conn, model.Yil, model.Ay))
            return Conflict(new { basarili = false, mesaj = "Bu ay kilitlidir. Kayıt silinemez." });

        await using var accessCmd = new MySqlCommand(
            @"SELECT per_statu, birim_adi FROM personeller
              WHERE per_no = @PersonelId AND aktif_mi = 1 LIMIT 1",
            conn);
        accessCmd.Parameters.AddWithValue("@PersonelId", model.PersonelId);
        await using var accessReader = await accessCmd.ExecuteReaderAsync();
        if (!await accessReader.ReadAsync())
            return BadRequest(new { basarili = false, mesaj = "Personel bulunamadı veya pasif." });

        var statu = accessReader.IsDBNull(0) ? "" : accessReader.GetString(0);
        var personelBirim = accessReader.IsDBNull(1) ? "" : accessReader.GetString(1);
        if (!IsPartTimeWorkerStatus(statu))
            return BadRequest(new { basarili = false, mesaj = "Yalnızca Part Time İşçi kaydı silinebilir." });

        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var kullaniciBirim = HttpContext.Session.GetString("Birim") ?? "";
        if (rol != "admin" && !string.IsNullOrWhiteSpace(kullaniciBirim) &&
            !personelBirim.Equals(kullaniciBirim, StringComparison.OrdinalIgnoreCase))
            return StatusCode(403, new { basarili = false, mesaj = "Bu birimin işçi kaydını değiştirme yetkiniz yok." });

        await accessReader.CloseAsync();

        await using var cmd = new MySqlCommand(
            "DELETE FROM puantaj_isci_kayitlari WHERE personel_id = @PersonelId AND yil = @Yil AND ay = @Ay AND gun = @Gun",
            conn);
        cmd.Parameters.AddWithValue("@PersonelId", model.PersonelId);
        cmd.Parameters.AddWithValue("@Yil", model.Yil);
        cmd.Parameters.AddWithValue("@Ay", model.Ay);
        cmd.Parameters.AddWithValue("@Gun", model.Gun);
        await cmd.ExecuteNonQueryAsync();
        return Json(new { basarili = true, mesaj = "Kayıt silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> AyKilitliMi(int yil, int ay)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        await using var conn = await _dbFactory.CreateConnectionAsync();
        return Json(new { kilitli = await AyKilitKontrol.KilitliMiAsync(conn, yil, ay) });
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> RaporPdf(int yil, int ay, string? birim, string? arama)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (yil is < 1 or > 9999 || ay is < 1 or > 12)
            return BadRequest("Geçersiz puantaj dönemi.");

        var birimFiltresi = BirimFiltresiniCoz(birim);
        var tablo = await GetRaporKayitlariAsync(yil, ay, birimFiltresi, arama);
        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var raporBirimi = rol.Equals("admin", StringComparison.OrdinalIgnoreCase) && birimFiltresi == "all"
            ? "Tüm Birimler"
            : birimFiltresi;
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var veri = new DataSet("Data") { Locale = culture };
        veri.Tables.Add(tablo);
        var parametreler = new Dictionary<string, object?>
        {
            ["BaslikAdi"] = "PUANTAJ İŞÇİ RAPORU",
            ["OlusturanAd"] = HttpContext.Session.GetString("KullaniciAdi") ?? "",
            ["TarihUretim"] = DateTime.Now.ToString("dd.MM.yyyy HH:mm", culture),
            ["Donem"] = $"{culture.DateTimeFormat.GetMonthName(ay)} {yil}",
            ["BirimAdi"] = raporBirimi,
            ["KayitSayisi"] = tablo.Rows.Count,
            ["ImzaBirimSorumlusu"] = "",
            ["ImzaBelediyeBaskani"] = "",
            ["Filigran"] = null
        };
        var cikti = _raporServisi.Pdf(RaporKaydi.PuantajIsci, RaporYonu.Yatay, veri, parametreler);
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        return File(cikti.Icerik, "application/pdf", $"puantaj-isci-{yil}-{ay:D2}.pdf");
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> RaporExcel(int yil, int ay, string? birim, string? arama)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (yil is < 1 or > 9999 || ay is < 1 or > 12)
            return BadRequest("Geçersiz puantaj dönemi.");

        var birimFiltresi = BirimFiltresiniCoz(birim);
        var tablo = await GetRaporKayitlariAsync(yil, ay, birimFiltresi, arama);
        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var raporBirimi = rol.Equals("admin", StringComparison.OrdinalIgnoreCase) && birimFiltresi == "all"
            ? "Tüm Birimler"
            : birimFiltresi;
        var excel = ExcelOlustur(tablo, yil, ay, raporBirimi);
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"puantaj-isci-{yil}-{ay:D2}.xlsx");
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> TopluRaporPdf(int yil, int ay, string? birim, string? arama)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (yil is < 1 or > 9999 || ay is < 1 or > 12)
            return BadRequest("Geçersiz puantaj dönemi.");

        var birimFiltresi = BirimFiltresiniCoz(birim);
        var tablo = await GetTopluRaporKayitlariAsync(yil, ay, birimFiltresi, arama);
        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var raporBirimi = rol.Equals("admin", StringComparison.OrdinalIgnoreCase) && birimFiltresi == "all"
            ? "Tüm Birimler"
            : birimFiltresi;
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var veri = new DataSet("Data") { Locale = culture };
        veri.Tables.Add(tablo);
        var parametreler = new Dictionary<string, object?>
        {
            ["BaslikAdi"] = "PUANTAJ İŞÇİ TOPLU RAPORU",
            ["OlusturanAd"] = HttpContext.Session.GetString("KullaniciAdi") ?? "",
            ["TarihUretim"] = DateTime.Now.ToString("dd.MM.yyyy HH:mm", culture),
            ["Donem"] = $"{culture.DateTimeFormat.GetMonthName(ay)} {yil}",
            ["BirimAdi"] = raporBirimi,
            ["KayitSayisi"] = tablo.Rows.Count,
            ["ImzaBirimSorumlusu"] = "",
            ["ImzaBelediyeBaskani"] = "",
            ["Filigran"] = null
        };
        var cikti = _raporServisi.Pdf(RaporKaydi.PuantajIsciToplu, RaporYonu.Yatay, veri, parametreler);
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        return File(cikti.Icerik, "application/pdf", $"puantaj-isci-toplu-{yil}-{ay:D2}.pdf");
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> TopluRaporExcel(int yil, int ay, string? birim, string? arama)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciAdi")))
            return Unauthorized();
        if (yil is < 1 or > 9999 || ay is < 1 or > 12)
            return BadRequest("Geçersiz puantaj dönemi.");

        var birimFiltresi = BirimFiltresiniCoz(birim);
        var tablo = await GetTopluRaporKayitlariAsync(yil, ay, birimFiltresi, arama);
        var rol = HttpContext.Session.GetString("Rol") ?? "birim_amiri";
        var raporBirimi = rol.Equals("admin", StringComparison.OrdinalIgnoreCase) && birimFiltresi == "all"
            ? "Tüm Birimler"
            : birimFiltresi;
        var excel = TopluExcelOlustur(tablo, yil, ay, raporBirimi);
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"puantaj-isci-toplu-{yil}-{ay:D2}.xlsx");
    }

    private async Task<DataTable> GetRaporKayitlariAsync(int yil, int ay, string? birim, string? arama)
    {
        var rol = (HttpContext.Session.GetString("Rol") ?? "birim_amiri").Trim().ToLowerInvariant();
        var tumBirimler = rol == "admin" && birim == "all";
        var aramaMetni = (arama ?? "").Trim();
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var compareInfo = culture.CompareInfo;
        var tablo = new DataTable("Kayitlar")
        {
            Locale = CultureInfo.GetCultureInfo("tr-TR")
        };
        tablo.Columns.Add("Personel", typeof(string));
        tablo.Columns.Add("Birim", typeof(string));
        tablo.Columns.Add("Tarih", typeof(DateTime));
        tablo.Columns.Add("Baslangic", typeof(string));
        tablo.Columns.Add("Bitis", typeof(string));
        tablo.Columns.Add("SureSaat", typeof(decimal));
        tablo.Columns.Add("CalismaGunu", typeof(decimal));
        tablo.Columns.Add("Aciklama", typeof(string));

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);
        await using var cmd = new MySqlCommand(
            @"SELECT p.ad, p.soyad, p.birim_adi, p.per_statu,
                     k.gun, k.baslangic_saati, k.bitis_saati, k.aciklama
              FROM puantaj_isci_kayitlari k
              INNER JOIN personeller p ON p.per_no = k.personel_id
              WHERE k.yil = @Yil AND k.ay = @Ay AND p.aktif_mi = 1
                AND (@TumBirimler = 1 OR p.birim_adi = @Birim)
              ORDER BY p.birim_adi, p.ad, p.soyad, k.gun",
            conn);
        cmd.Parameters.AddWithValue("@Yil", yil);
        cmd.Parameters.AddWithValue("@Ay", ay);
        cmd.Parameters.AddWithValue("@TumBirimler", tumBirimler);
        cmd.Parameters.AddWithValue("@Birim", birim ?? "");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var statu = reader.IsDBNull(3) ? "" : reader.GetString(3);
            if (!IsPartTimeWorkerStatus(statu))
                continue;

            var baslangic = ToTimeSpan(reader.GetValue(5));
            var bitis = ToTimeSpan(reader.GetValue(6));
            var dakika = (decimal)(bitis - baslangic).TotalMinutes;
            var personel = $"{(reader.IsDBNull(0) ? "" : reader.GetString(0))} {(reader.IsDBNull(1) ? "" : reader.GetString(1))}".Trim();
            if (!string.IsNullOrEmpty(aramaMetni) &&
                compareInfo.IndexOf(personel, aramaMetni, CompareOptions.IgnoreCase) < 0)
                continue;

            var row = tablo.NewRow();
            row["Personel"] = personel;
            row["Birim"] = reader.IsDBNull(2) ? "" : reader.GetString(2);
            row["Tarih"] = new DateTime(yil, ay, reader.GetInt32(4));
            row["Baslangic"] = FormatTime(reader.GetValue(5));
            row["Bitis"] = FormatTime(reader.GetValue(6));
            row["SureSaat"] = dakika / 60m;
            row["CalismaGunu"] = dakika > 0 ? dakika / 450m : 0m;
            row["Aciklama"] = reader.IsDBNull(7) ? "" : reader.GetString(7);
            tablo.Rows.Add(row);
        }

        return tablo;
    }

    private async Task<DataTable> GetTopluRaporKayitlariAsync(int yil, int ay, string? birim, string? arama)
    {
        var rol = (HttpContext.Session.GetString("Rol") ?? "birim_amiri").Trim().ToLowerInvariant();
        var tumBirimler = rol == "admin" && birim == "all";
        var aramaMetni = (arama ?? "").Trim();
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var compareInfo = culture.CompareInfo;
        var comparer = StringComparer.Create(culture, ignoreCase: false);
        var tablo = new DataTable("PersonelToplamlari")
        {
            Locale = CultureInfo.GetCultureInfo("tr-TR")
        };
        tablo.Columns.Add("Personel", typeof(string));
        tablo.Columns.Add("Birim", typeof(string));
        tablo.Columns.Add("KayitGunu", typeof(int));
        tablo.Columns.Add("SureSaat", typeof(decimal));
        tablo.Columns.Add("CalismaGunu", typeof(decimal));
        var personelToplamlari = new Dictionary<string, TopluRaporSatiri>(StringComparer.OrdinalIgnoreCase);

        await using var conn = await _dbFactory.CreateConnectionAsync();
        await EnsureTableAsync(conn);
        await using var cmd = new MySqlCommand(
            @"SELECT p.per_no, p.ad, p.soyad, p.birim_adi, p.per_statu,
                     k.gun, k.baslangic_saati, k.bitis_saati
              FROM puantaj_isci_kayitlari k
              INNER JOIN personeller p ON p.per_no = k.personel_id
              WHERE k.yil = @Yil AND k.ay = @Ay AND p.aktif_mi = 1
                AND (@TumBirimler = 1 OR p.birim_adi = @Birim)
              ORDER BY p.birim_adi, p.ad, p.soyad, k.gun",
            conn);
        cmd.Parameters.AddWithValue("@Yil", yil);
        cmd.Parameters.AddWithValue("@Ay", ay);
        cmd.Parameters.AddWithValue("@TumBirimler", tumBirimler);
        cmd.Parameters.AddWithValue("@Birim", birim ?? "");

        await using (var reader = await cmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                var statu = reader.IsDBNull(4) ? "" : reader.GetString(4);
                if (!IsPartTimeWorkerStatus(statu))
                    continue;

                var personel = $"{(reader.IsDBNull(1) ? "" : reader.GetString(1))} {(reader.IsDBNull(2) ? "" : reader.GetString(2))}".Trim();
                if (!string.IsNullOrEmpty(aramaMetni) &&
                    compareInfo.IndexOf(personel, aramaMetni, CompareOptions.IgnoreCase) < 0)
                    continue;

                var personelId = reader.GetString(0);
                var birimAdi = reader.IsDBNull(3) ? "" : reader.GetString(3);
                var dakika = (decimal)(ToTimeSpan(reader.GetValue(7)) - ToTimeSpan(reader.GetValue(6))).TotalMinutes;
                if (!personelToplamlari.TryGetValue(personelId, out var toplam))
                {
                    toplam = new TopluRaporSatiri(personel, birimAdi);
                    personelToplamlari.Add(personelId, toplam);
                }

                toplam.KayitGunu++;
                toplam.SureSaat += dakika / 60m;
                toplam.CalismaGunu += dakika > 0 ? dakika / 450m : 0m;
            }
        }

        foreach (var toplam in personelToplamlari.Values
                     .OrderBy(x => x.Birim, comparer)
                     .ThenBy(x => x.Personel, comparer))
        {
            tablo.Rows.Add(toplam.Personel, toplam.Birim, toplam.KayitGunu, toplam.SureSaat, toplam.CalismaGunu);
        }

        return tablo;
    }

    private string BirimFiltresiniCoz(string? birim)
    {
        var rol = (HttpContext.Session.GetString("Rol") ?? "birim_amiri").Trim().ToLowerInvariant();
        if (rol != "admin")
            return HttpContext.Session.GetString("Birim") ?? "";
        return string.IsNullOrWhiteSpace(birim) ? "all" : birim;
    }

    private static byte[] TopluExcelOlustur(DataTable tablo, int yil, int ay, string birim)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Toplu Rapor");
        const int kolonSayisi = 5;
        const int baslikSatiri = 5;

        worksheet.Range(1, 1, 1, kolonSayisi).Merge();
        worksheet.Cell(1, 1).Value = "PUANTAJ İŞÇİ TOPLU RAPORU";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Range(2, 1, 2, kolonSayisi).Merge();
        worksheet.Cell(2, 1).Value =
            $"Dönem: {culture.DateTimeFormat.GetMonthName(ay)} {yil}    |    Birim: {birim}";
        worksheet.Range(3, 1, 3, kolonSayisi).Merge();
        worksheet.Cell(3, 1).Value = $"Personel sayısı: {tablo.Rows.Count}";

        var basliklar = new[] { "Personel", "Birim", "Kayıt Günü", "Toplam Saat", "Çalışma Günü" };
        for (var i = 0; i < basliklar.Length; i++)
            worksheet.Cell(baslikSatiri, i + 1).Value = basliklar[i];

        var kolonGenislikleri = new[] { 30, 25, 16, 18, 18 };
        for (var i = 0; i < kolonGenislikleri.Length; i++)
            worksheet.Column(i + 1).Width = kolonGenislikleri[i];

        var headerRange = worksheet.Range(baslikSatiri, 1, baslikSatiri, kolonSayisi);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 58, 138);
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        var satir = baslikSatiri + 1;
        foreach (DataRow kayit in tablo.Rows)
        {
            worksheet.Cell(satir, 1).SetValue((string)kayit["Personel"]);
            worksheet.Cell(satir, 2).SetValue((string)kayit["Birim"]);
            worksheet.Cell(satir, 3).SetValue((int)kayit["KayitGunu"]);
            worksheet.Cell(satir, 4).SetValue((decimal)kayit["SureSaat"]);
            worksheet.Cell(satir, 5).SetValue((decimal)kayit["CalismaGunu"]);
            satir++;
        }

        if (tablo.Rows.Count == 0)
        {
            worksheet.Cell(satir, 1).Value = "Kayıt bulunamadı.";
            worksheet.Range(satir, 1, satir, kolonSayisi).Merge();
            satir++;
        }
        else
        {
            var veriAraligi = worksheet.Range(baslikSatiri + 1, 1, satir - 1, kolonSayisi);
            veriAraligi.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            veriAraligi.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(baslikSatiri + 1, 4, satir - 1, 5).Style.NumberFormat.Format = "0.00";
            worksheet.Range(baslikSatiri, 1, satir - 1, kolonSayisi).SetAutoFilter();
        }

        var toplamAraligi = worksheet.Range(satir, 1, satir, kolonSayisi);
        toplamAraligi.Style.Font.Bold = true;
        toplamAraligi.Style.Fill.BackgroundColor = XLColor.FromArgb(229, 231, 235);
        toplamAraligi.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range(satir, 1, satir, 2).Merge();
        worksheet.Cell(satir, 1).Value = "TOPLAM";
        worksheet.Cell(satir, 3).FormulaA1 = tablo.Rows.Count == 0
            ? "0"
            : $"SUM(C{baslikSatiri + 1}:C{satir - 1})";
        worksheet.Cell(satir, 4).FormulaA1 = tablo.Rows.Count == 0
            ? "0"
            : $"SUM(D{baslikSatiri + 1}:D{satir - 1})";
        worksheet.Cell(satir, 5).FormulaA1 = tablo.Rows.Count == 0
            ? "0"
            : $"SUM(E{baslikSatiri + 1}:E{satir - 1})";
        worksheet.Range(satir, 4, satir, 5).Style.NumberFormat.Format = "0.00";

        worksheet.SheetView.FreezeRows(baslikSatiri);
        worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        worksheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        worksheet.PageSetup.FitToPages(1, 0);
        worksheet.PageSetup.PrintAreas.Add(1, 1, satir, kolonSayisi);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] ExcelOlustur(DataTable tablo, int yil, int ay, string birim)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("İşçi Puantaj");
        const int kolonSayisi = 8;
        const int baslikSatiri = 5;

        worksheet.Range(1, 1, 1, kolonSayisi).Merge();
        worksheet.Cell(1, 1).Value = "PUANTAJ İŞÇİ RAPORU";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Range(2, 1, 2, kolonSayisi).Merge();
        worksheet.Cell(2, 1).Value =
            $"Dönem: {culture.DateTimeFormat.GetMonthName(ay)} {yil}    |    Birim: {birim}";
        worksheet.Range(3, 1, 3, kolonSayisi).Merge();
        worksheet.Cell(3, 1).Value = $"Kayıt sayısı: {tablo.Rows.Count}";

        var basliklar = new[] { "Personel", "Birim", "Tarih", "Başlangıç", "Bitiş", "Saat", "Çalışma Günü", "Açıklama" };
        for (var i = 0; i < basliklar.Length; i++)
            worksheet.Cell(baslikSatiri, i + 1).Value = basliklar[i];

        var kolonGenislikleri = new[] { 26, 22, 14, 13, 13, 12, 16, 50 };
        for (var i = 0; i < kolonGenislikleri.Length; i++)
            worksheet.Column(i + 1).Width = kolonGenislikleri[i];

        var headerRange = worksheet.Range(baslikSatiri, 1, baslikSatiri, kolonSayisi);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 58, 138);
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        var satir = baslikSatiri + 1;
        foreach (DataRow kayit in tablo.Rows)
        {
            worksheet.Cell(satir, 1).SetValue((string)kayit["Personel"]);
            worksheet.Cell(satir, 2).SetValue((string)kayit["Birim"]);
            worksheet.Cell(satir, 3).SetValue((DateTime)kayit["Tarih"]);
            worksheet.Cell(satir, 4).SetValue((string)kayit["Baslangic"]);
            worksheet.Cell(satir, 5).SetValue((string)kayit["Bitis"]);
            worksheet.Cell(satir, 6).SetValue((decimal)kayit["SureSaat"]);
            worksheet.Cell(satir, 7).SetValue((decimal)kayit["CalismaGunu"]);
            worksheet.Cell(satir, 8).SetValue((string)kayit["Aciklama"]);
            satir++;
        }

        if (tablo.Rows.Count == 0)
        {
            worksheet.Cell(satir, 1).Value = "Kayıt bulunamadı.";
            worksheet.Range(satir, 1, satir, kolonSayisi).Merge();
            satir++;
        }
        else
        {
            var veriAraligi = worksheet.Range(baslikSatiri + 1, 1, satir - 1, kolonSayisi);
            veriAraligi.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            veriAraligi.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(baslikSatiri + 1, 3, satir - 1, 3).Style.NumberFormat.Format = "dd.mm.yyyy";
            worksheet.Range(baslikSatiri + 1, 6, satir - 1, 6).Style.NumberFormat.Format = "0.00";
            worksheet.Range(baslikSatiri + 1, 7, satir - 1, 7).Style.NumberFormat.Format = "0.00";
            worksheet.Range(baslikSatiri + 1, 8, satir - 1, 8).Style.Alignment.WrapText = true;
            worksheet.Range(baslikSatiri, 1, satir - 1, kolonSayisi).SetAutoFilter();
        }

        var toplamAraligi = worksheet.Range(satir, 1, satir, kolonSayisi);
        toplamAraligi.Style.Font.Bold = true;
        toplamAraligi.Style.Fill.BackgroundColor = XLColor.FromArgb(229, 231, 235);
        toplamAraligi.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range(satir, 1, satir, 5).Merge();
        worksheet.Cell(satir, 1).Value = "TOPLAM SAAT";
        worksheet.Cell(satir, 6).FormulaA1 = tablo.Rows.Count == 0
            ? "0"
            : $"SUM(F{baslikSatiri + 1}:F{satir - 1})";
        worksheet.Cell(satir, 6).Style.NumberFormat.Format = "0.00";
        worksheet.Cell(satir, 7).FormulaA1 = tablo.Rows.Count == 0
            ? "0"
            : $"SUM(G{baslikSatiri + 1}:G{satir - 1})";
        worksheet.Cell(satir, 7).Style.NumberFormat.Format = "0.00";

        worksheet.SheetView.FreezeRows(baslikSatiri);
        worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        worksheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        worksheet.PageSetup.FitToPages(1, 0);
        worksheet.PageSetup.PrintAreas.Add(1, 1, satir, kolonSayisi);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static TimeSpan ToTimeSpan(object value) =>
        value is TimeSpan time ? time : TimeSpan.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!);

    private static bool IsPartTimeWorkerStatus(string statu)
    {
        if (string.IsNullOrWhiteSpace(statu))
            return false;
        var normalized = statu.Trim().ToUpperInvariant()
            .Replace("İ", "I").Replace("ı", "I")
            .Replace("Ş", "S").Replace("Ğ", "G")
            .Replace("Ü", "U").Replace("Ö", "O").Replace("Ç", "C");
        var compact = new string(normalized.Where(char.IsLetterOrDigit).ToArray());
        return compact.Contains("PARTTIME") && compact.Contains("ISCI");
    }

    private static bool TryParseTime(string value, out TimeSpan time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(value))
            return false;
        return TimeSpan.TryParse(value, out time) && time.TotalHours is >= 0 and < 24;
    }

    private static string FormatTime(object value)
    {
        if (value is TimeSpan time)
            return $"{time.Hours:D2}:{time.Minutes:D2}";
        var text = Convert.ToString(value);
        return string.IsNullOrWhiteSpace(text) ? "" : text[..Math.Min(5, text.Length)];
    }

    private static async Task EnsureTableAsync(MySqlConnection conn)
    {
        await using var cmd = new MySqlCommand(
            @"CREATE TABLE IF NOT EXISTS puantaj_isci_kayitlari (
                id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
                personel_id VARCHAR(50) NOT NULL,
                yil INT NOT NULL,
                ay INT NOT NULL,
                gun INT NOT NULL,
                baslangic_saati TIME NOT NULL,
                bitis_saati TIME NOT NULL,
                aciklama VARCHAR(500) NULL,
                kayit_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                UNIQUE KEY uq_puantaj_isci_personel_gun (personel_id, yil, ay, gun),
                KEY idx_puantaj_isci_donem (yil, ay),
                KEY idx_puantaj_isci_personel (personel_id)
            )",
            conn);
        await cmd.ExecuteNonQueryAsync();
    }

    private sealed class TopluRaporSatiri(string personel, string birim)
    {
        public string Personel { get; } = personel;
        public string Birim { get; } = birim;
        public int KayitGunu { get; set; }
        public decimal SureSaat { get; set; }
        public decimal CalismaGunu { get; set; }
    }
}
