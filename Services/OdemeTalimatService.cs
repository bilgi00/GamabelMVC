using System.Text.Json;
using System.Globalization;
using MySqlConnector;
using gamabelmvc.Models.PRS;

namespace gamabelmvc.Services;

public class OdemeTalimatService
{
    private readonly string _connectionString;

    public OdemeTalimatService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MyConnection")!;
    }

    // -----------------------------------------------------------------------
    // ANA LISTE
    // -----------------------------------------------------------------------
    public async Task<List<OtImportBatch>> GetSonYuklemelerAsync(int limit = 10)
    {
        var result = new List<OtImportBatch>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand(
            "SELECT id, dosya_adi, yukleme_tarihi, satir_sayisi FROM prs_ot_import_batchlari ORDER BY yukleme_tarihi DESC LIMIT @limit",
            connection);
        cmd.Parameters.AddWithValue("@limit", limit);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OtImportBatch
            {
                Id = reader.GetInt32(0),
                DosyaAdi = reader.GetString(1),
                YuklemeTarihi = reader.GetDateTime(2),
                SatirSayisi = reader.GetInt32(3)
            });
        }
        return result;
    }

    public async Task<List<OtTalimat>> GetSonTalimatlarAsync(int limit = 10)
    {
        var result = new List<OtTalimat>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand(
            @"SELECT t.id, t.talimat_no, t.tarih, t.banka_id, b.sube_adi,
                     t.toplam_tutar, t.toplam_adet, t.hazirlayan_kullanici
              FROM prs_ot_talimatlar t
              LEFT JOIN prs_ot_bankalar b ON b.id = t.banka_id
              ORDER BY t.id DESC LIMIT @limit",
            connection);
        cmd.Parameters.AddWithValue("@limit", limit);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OtTalimat
            {
                Id = reader.GetInt32(0),
                TalimatNo = reader.GetString(1),
                Tarih = reader.GetDateTime(2),
                BankaId = reader.GetInt32(3),
                BankaSubeAdi = reader.IsDBNull(4) ? "" : reader.GetString(4),
                ToplamTutar = reader.GetDecimal(5),
                ToplamAdet = reader.GetInt32(6),
                HazirlayanKullanici = reader.GetString(7)
            });
        }
        return result;
    }

    public async Task<List<OtTalimatTaslagi>> GetTaslaklarAsync()
    {
        var result = new List<OtTalimatTaslagi>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand(
            @"SELECT d.id, d.talimat_tarihi, d.banka_id, b.sube_adi,
                     d.hazirlayan_kullanici, d.guncelleme_tarihi,
                     s.firma_id, s.fatura_adi, s.tutar
              FROM prs_ot_taslak_talimatlar d
              LEFT JOIN prs_ot_bankalar b ON b.id = d.banka_id
              LEFT JOIN prs_ot_taslak_talimat_satirlari s ON s.taslak_id = d.id
              ORDER BY d.guncelleme_tarihi DESC, d.id DESC, s.sira, s.id",
            connection);
        await using var reader = await cmd.ExecuteReaderAsync();
        var taslakById = new Dictionary<int, OtTalimatTaslagi>();
        while (await reader.ReadAsync())
        {
            var id = reader.GetInt32(0);
            if (!taslakById.TryGetValue(id, out var taslak))
            {
                taslak = new OtTalimatTaslagi
                {
                    Id = id,
                    TalimatTarihi = reader.IsDBNull(1) ? null : reader.GetDateTime(1),
                    BankaId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    BankaSubeAdi = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    HazirlayanKullanici = reader.GetString(4),
                    GuncellemeTarihi = reader.GetDateTime(5)
                };
                taslakById.Add(id, taslak);
                result.Add(taslak);
            }

            var faturaAdi = reader.IsDBNull(7) ? string.Empty : reader.GetString(7);
            var tutarText = reader.IsDBNull(8) ? string.Empty : reader.GetString(8).Replace(',', '.');
            if (!reader.IsDBNull(6) &&
                !string.IsNullOrWhiteSpace(faturaAdi) &&
                decimal.TryParse(
                    tutarText,
                    System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var tutar) &&
                tutar >= 0.01m && tutar <= 999999999.99m)
            {
                taslak.ToplamAdet++;
                taslak.ToplamTutar += tutar;
            }
        }
        return result;
    }

    public async Task<ManuelTalimatModel?> GetTaslakAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var model = new ManuelTalimatModel
        {
            TaslakId = id,
            Satirlar = new List<ManuelTalimatSatiriModel>()
        };

        var headerCmd = new MySqlCommand(
            @"SELECT talimat_tarihi, banka_id
              FROM prs_ot_taslak_talimatlar
              WHERE id = @id",
            connection);
        headerCmd.Parameters.AddWithValue("@id", id);
        await using (var reader = await headerCmd.ExecuteReaderAsync())
        {
            if (!await reader.ReadAsync())
                return null;

            model.TalimatTarihi = reader.IsDBNull(0) ? null : reader.GetDateTime(0);
            model.BankaId = reader.IsDBNull(1) ? null : reader.GetInt32(1);
        }

        var rowsCmd = new MySqlCommand(
            @"SELECT firma_id, fatura_adi, tutar
              FROM prs_ot_taslak_talimat_satirlari
              WHERE taslak_id = @id
              ORDER BY sira, id",
            connection);
        rowsCmd.Parameters.AddWithValue("@id", id);
        await using var rowsReader = await rowsCmd.ExecuteReaderAsync();
        while (await rowsReader.ReadAsync())
        {
            model.Satirlar.Add(new ManuelTalimatSatiriModel
            {
                FirmaId = rowsReader.IsDBNull(0) ? null : rowsReader.GetInt32(0),
                FaturaAdi = rowsReader.IsDBNull(1) ? string.Empty : rowsReader.GetString(1),
                Tutar = rowsReader.IsDBNull(2) ? string.Empty : rowsReader.GetString(2)
            });
        }

        if (model.Satirlar.Count == 0)
            model.Satirlar.Add(new ManuelTalimatSatiriModel());

        return model;
    }

    public async Task<int> TaslakKaydetAsync(ManuelTalimatModel model, string kullaniciAdi)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        try
        {
            int taslakId;
            if (model.TaslakId is > 0)
            {
                var existsCmd = new MySqlCommand(
                    "SELECT id FROM prs_ot_taslak_talimatlar WHERE id = @id FOR UPDATE",
                    connection, tx);
                existsCmd.Parameters.AddWithValue("@id", model.TaslakId.Value);
                var existingId = await existsCmd.ExecuteScalarAsync();
                if (existingId == null || existingId == DBNull.Value)
                    throw new InvalidOperationException("Düzenlenecek taslak bulunamadı.");

                taslakId = Convert.ToInt32(existingId);
                var updateCmd = new MySqlCommand(
                    @"UPDATE prs_ot_taslak_talimatlar
                      SET talimat_tarihi = @tarih, banka_id = @banka,
                          guncelleme_tarihi = CURRENT_TIMESTAMP
                      WHERE id = @id",
                    connection, tx);
                updateCmd.Parameters.AddWithValue("@tarih", (object?)model.TalimatTarihi?.Date ?? DBNull.Value);
                updateCmd.Parameters.AddWithValue("@banka", (object?)model.BankaId ?? DBNull.Value);
                updateCmd.Parameters.AddWithValue("@id", taslakId);
                await updateCmd.ExecuteNonQueryAsync();

                var deleteRowsCmd = new MySqlCommand(
                    "DELETE FROM prs_ot_taslak_talimat_satirlari WHERE taslak_id = @id",
                    connection, tx);
                deleteRowsCmd.Parameters.AddWithValue("@id", taslakId);
                await deleteRowsCmd.ExecuteNonQueryAsync();
            }
            else
            {
                var insertCmd = new MySqlCommand(
                    @"INSERT INTO prs_ot_taslak_talimatlar
                      (talimat_tarihi, banka_id, hazirlayan_kullanici)
                      VALUES (@tarih, @banka, @kullanici)",
                    connection, tx);
                insertCmd.Parameters.AddWithValue("@tarih", (object?)model.TalimatTarihi?.Date ?? DBNull.Value);
                insertCmd.Parameters.AddWithValue("@banka", (object?)model.BankaId ?? DBNull.Value);
                insertCmd.Parameters.AddWithValue("@kullanici", kullaniciAdi);
                await insertCmd.ExecuteNonQueryAsync();
                taslakId = (int)insertCmd.LastInsertedId;
            }

            var satirlar = model.Satirlar ?? new List<ManuelTalimatSatiriModel>();
            for (var index = 0; index < satirlar.Count; index++)
            {
                var satir = satirlar[index];
                var insertRowCmd = new MySqlCommand(
                    @"INSERT INTO prs_ot_taslak_talimat_satirlari
                      (taslak_id, sira, firma_id, fatura_adi, tutar)
                      VALUES (@taslakId, @sira, @firmaId, @faturaAdi, @tutar)",
                    connection, tx);
                insertRowCmd.Parameters.AddWithValue("@taslakId", taslakId);
                insertRowCmd.Parameters.AddWithValue("@sira", index);
                insertRowCmd.Parameters.AddWithValue("@firmaId", (object?)satir.FirmaId ?? DBNull.Value);
                insertRowCmd.Parameters.AddWithValue(
                    "@faturaAdi",
                    string.IsNullOrWhiteSpace(satir.FaturaAdi) ? DBNull.Value : satir.FaturaAdi.Trim());
                insertRowCmd.Parameters.AddWithValue(
                    "@tutar",
                    string.IsNullOrWhiteSpace(satir.Tutar) ? DBNull.Value : satir.Tutar.Trim());
                await insertRowCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return taslakId;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // -----------------------------------------------------------------------
    // FATURA SEÇİM
    // -----------------------------------------------------------------------
    public async Task<List<OtAcikFatura>> GetBatchFaturalariAsync(int batchId)
    {
        var result = new List<OtAcikFatura>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var cmd = new MySqlCommand(
            @"SELECT 
                f.id, 
                f.cari_kart, 
                f.fatura_no, 
                f.bakiye, 
                f.odeme_durumu,
                f.import_batch_id
              FROM prs_ot_acik_faturalar f
              WHERE f.import_batch_id = @bid
                AND f.odeme_durumu = 'bekliyor'
                AND f.odemeye_dahil_edildi = 0
              ORDER BY f.cari_kart, f.fatura_no",
            connection);
        
        cmd.Parameters.AddWithValue("@bid", batchId);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OtAcikFatura
            {
                Id = reader.GetInt32(0),
                CariKart = reader.GetString(1),
                FaturaNo = reader.GetString(2),
                Bakiye = reader.GetDecimal(3),
                OdemeDurumu = reader.IsDBNull(4) ? "" : reader.GetString(4),
                ImportBatchId = reader.GetInt32(5)
            });
        }
        return result;
    }

    public async Task<List<OtAcikFatura>> GetTumAcikFaturalarAsync()
    {
        var result = new List<OtAcikFatura>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var cmd = new MySqlCommand(
            @"SELECT 
                f.id, 
                f.cari_kart, 
                f.fatura_no, 
                f.bakiye, 
                f.odeme_durumu,
                f.import_batch_id
              FROM prs_ot_acik_faturalar f
              WHERE f.odeme_durumu = 'bekliyor'
                AND f.odemeye_dahil_edildi = 0
              ORDER BY f.cari_kart, f.fatura_no",
            connection);
        
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OtAcikFatura
            {
                Id = reader.GetInt32(0),
                CariKart = reader.GetString(1),
                FaturaNo = reader.GetString(2),
                Bakiye = reader.GetDecimal(3),
                OdemeDurumu = reader.IsDBNull(4) ? "" : reader.GetString(4),
                ImportBatchId = reader.GetInt32(5)
            });
        }
        return result;
    }

    public async Task<List<OtAcikFatura>> GetAcikFaturalarByIdsAsync(List<int> ids)
    {
        var result = new List<OtAcikFatura>();
        if (ids == null || ids.Count == 0)
            return result;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        var inClause = string.Join(",", ids.Select((_, index) => $"@id{index}"));
        var cmd = new MySqlCommand($@"
            SELECT id, cari_kart, fatura_no, bakiye, odeme_durumu, import_batch_id
            FROM prs_ot_acik_faturalar
            WHERE id IN ({inClause})
            ORDER BY cari_kart, fatura_no",
            connection);

        for (var index = 0; index < ids.Count; index++)
            cmd.Parameters.AddWithValue($"@id{index}", ids[index]);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OtAcikFatura
            {
                Id = reader.GetInt32(0),
                CariKart = reader.GetString(1),
                FaturaNo = reader.GetString(2),
                Bakiye = reader.GetDecimal(3),
                OdemeDurumu = reader.IsDBNull(4) ? "bekliyor" : reader.GetString(4),
                ImportBatchId = reader.GetInt32(5)
            });
        }

        return result;
    }

   public async Task<List<OtFaturaViewModel>> GetBatchFaturalariWithFirmaAsync(int batchId)
{
    var result = new List<OtFaturaViewModel>();
    await using var connection = new MySqlConnection(_connectionString);
    await connection.OpenAsync();
    
    var cmd = new MySqlCommand(
        @"SELECT 
            f.id, 
            f.cari_kart, 
            f.fatura_no, 
            f.fatura_tarihi,  -- ✅ YENİ
            f.bakiye, 
            f.odeme_durumu,
            f.import_batch_id,
            fm.odeme_ismi,
            fm.iban
          FROM prs_ot_acik_faturalar f
          LEFT JOIN prs_ot_firmalar fm ON f.cari_kart = fm.cari_ismi
          WHERE f.import_batch_id = @bid 
            AND f.odeme_durumu = 'bekliyor'
            AND f.odemeye_dahil_edildi = 0
          ORDER BY f.cari_kart, f.fatura_no",
        connection);
    
    cmd.Parameters.AddWithValue("@bid", batchId);
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        result.Add(new OtFaturaViewModel
        {
            Id = reader.GetInt32(0),
            CariKart = reader.GetString(1),
            FaturaNo = reader.GetString(2),
            FaturaTarihi = reader.IsDBNull(3) ? null : reader.GetDateTime(3),  // ✅ YENİ
            Bakiye = reader.GetDecimal(4),
            OdemeDurumu = reader.IsDBNull(5) ? "bekliyor" : reader.GetString(5),
            ImportBatchId = reader.GetInt32(6),
            OdemeIsmi = reader.IsDBNull(7) ? null : reader.GetString(7),
            IBAN = reader.IsDBNull(8) ? null : reader.GetString(8)
        });
    }
    return result;
}

public async Task<List<OtFaturaViewModel>> GetTumAcikFaturalarWithFirmaAsync()
{
    var result = new List<OtFaturaViewModel>();
    await using var connection = new MySqlConnection(_connectionString);
    await connection.OpenAsync();
    
    var cmd = new MySqlCommand(
        @"SELECT 
            f.id, 
            f.cari_kart, 
            f.fatura_no, 
            f.fatura_tarihi,  -- ✅ YENİ
            f.bakiye, 
            f.odeme_durumu,
            f.import_batch_id,
            fm.odeme_ismi,
            fm.iban
          FROM prs_ot_acik_faturalar f
          LEFT JOIN prs_ot_firmalar fm ON f.cari_kart = fm.cari_ismi
          WHERE f.odeme_durumu = 'bekliyor'
            AND f.odemeye_dahil_edildi = 0
          ORDER BY f.cari_kart, f.fatura_no",
        connection);
    
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        result.Add(new OtFaturaViewModel
        {
            Id = reader.GetInt32(0),
            CariKart = reader.GetString(1),
            FaturaNo = reader.GetString(2),
            FaturaTarihi = reader.IsDBNull(3) ? null : reader.GetDateTime(3),  // ✅ YENİ
            Bakiye = reader.GetDecimal(4),
            OdemeDurumu = reader.IsDBNull(5) ? "bekliyor" : reader.GetString(5),
            ImportBatchId = reader.GetInt32(6),
            OdemeIsmi = reader.IsDBNull(7) ? null : reader.GetString(7),
            IBAN = reader.IsDBNull(8) ? null : reader.GetString(8)
        });
    }
    return result;
} 

    public async Task<List<FaturaAraSonuc>> FaturaAraAsync(
        string? faturaNo,
        string? firmaAdi,
        int limit = 201)
    {
        var result = new List<FaturaAraSonuc>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        var sql = @"
            SELECT f.id, f.fatura_no, f.cari_kart, f.bakiye, f.odeme_durumu,
                   b.dosya_adi, t.id, t.talimat_no, t.tarih, t.durum, banka.sube_adi,
                   s.tutar, t.hazirlayan_kullanici, t.onaylayan_kullanici, t.onay_tarihi
            FROM prs_ot_acik_faturalar f
            LEFT JOIN prs_ot_import_batchlari b ON b.id = f.import_batch_id
            LEFT JOIN prs_ot_talimat_satiri_faturalari tf ON tf.acik_fatura_id = f.id
            LEFT JOIN prs_ot_talimat_satirlari s ON s.id = tf.talimat_satiri_id
            LEFT JOIN prs_ot_talimatlar t ON t.id = s.talimat_id
            LEFT JOIN prs_ot_bankalar banka ON banka.id = t.banka_id
            WHERE (@faturaNo = '' OR f.fatura_no LIKE @faturaNoPattern)
              AND (@firmaAdi = '' OR f.cari_kart LIKE @firmaAdiPattern)
            ORDER BY f.id DESC, t.tarih DESC, t.id DESC
            LIMIT @limit";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@faturaNo", faturaNo ?? string.Empty);
        command.Parameters.AddWithValue("@faturaNoPattern", $"%{faturaNo ?? string.Empty}%");
        command.Parameters.AddWithValue("@firmaAdi", firmaAdi ?? string.Empty);
        command.Parameters.AddWithValue("@firmaAdiPattern", $"%{firmaAdi ?? string.Empty}%");
        command.Parameters.AddWithValue("@limit", limit);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new FaturaAraSonuc
            {
                FaturaId = reader.GetInt32(0),
                FaturaNo = reader.GetString(1),
                FirmaAdi = reader.GetString(2),
                Bakiye = reader.GetDecimal(3),
                OdemeDurumu = reader.IsDBNull(4) ? "bilinmiyor" : reader.GetString(4),
                DosyaAdi = reader.IsDBNull(5) ? null : reader.GetString(5),
                TalimatId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                TalimatNo = reader.IsDBNull(7) ? null : reader.GetString(7),
                OdemeTarihi = reader.IsDBNull(8) ? null : reader.GetDateTime(8),
                TalimatDurumu = reader.IsDBNull(9) ? null : reader.GetString(9),
                BankaSubeAdi = reader.IsDBNull(10) ? null : reader.GetString(10),
                TalimatSatirTutari = reader.IsDBNull(11) ? null : reader.GetDecimal(11),
                HazirlayanKullanici = reader.IsDBNull(12) ? null : reader.GetString(12),
                OnaylayanKullanici = reader.IsDBNull(13) ? null : reader.GetString(13),
                OnayTarihi = reader.IsDBNull(14) ? null : reader.GetDateTime(14)
            });
        }

        return result;
    }

    // -----------------------------------------------------------------------
    // TALİMAT OLUŞTUR - GEÇİCİ (VERİTABANINA KAYIT YOK)
    // -----------------------------------------------------------------------
    public async Task<string> GetSonrakiTalimatNoAsync()
    {
        var yil = DateTime.Now.Year;
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand(
            "SELECT son_sira FROM prs_ot_talimat_siralari WHERE yil = @yil",
            connection);
        command.Parameters.AddWithValue("@yil", yil);
        var result = await command.ExecuteScalarAsync();
        var sonSira = result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);

        return $"G{DateTime.Now:yy}/{sonSira + 1}";
    }

    public OtTalimat? TalimatOlusturGecici(
        List<int> secilenFaturaIdleri,
        int bankaId,
        string hazirlayanKullanici,
        int batchId = 0,
        DateTime? talimatTarihi = null)
    {
        if (bankaId <= 0)
            throw new InvalidOperationException("Geçerli banka seçilmelidir.");

        secilenFaturaIdleri ??= new List<int>();
        secilenFaturaIdleri = secilenFaturaIdleri.Distinct().ToList();
        if (secilenFaturaIdleri.Count == 0)
            throw new InvalidOperationException("Ödemeye dahil edilecek fatura seçilmedi.");

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        var yil = DateTime.Now.Year;
        var siralamaCmd = new MySqlCommand(
            "SELECT son_sira FROM prs_ot_talimat_siralari WHERE yil = @yil",
            connection);
        siralamaCmd.Parameters.AddWithValue("@yil", yil);
        var siralamaResult = siralamaCmd.ExecuteScalar();
        var sonSira = siralamaResult == null || siralamaResult == DBNull.Value
            ? 0
            : Convert.ToInt32(siralamaResult);
        var sonrakiSira = sonSira + 1;

        var talimat = new OtTalimat
        {
            Id = 0,
            TalimatNo = $"G{DateTime.Now:yy}/{sonrakiSira}",
            Tarih = (talimatTarihi ?? DateTime.Today).Date,
            BankaId = bankaId,
            BankaSubeAdi = "",
            BankaIBAN = "",
            ToplamTutar = 0,
            ToplamAdet = 0,
            HazirlayanKullanici = hazirlayanKullanici,
            Durum = "beklemede",
            Satirlar = new List<OtTalimatSatiri>()
        };

        try
        {
            var inClause = string.Join(",", secilenFaturaIdleri.Select((_, i) => $"@fid{i}"));
            var faturaCmd = new MySqlCommand(
                $@"SELECT id, cari_kart, fatura_no, bakiye 
                   FROM prs_ot_acik_faturalar 
                   WHERE id IN ({inClause})",
                connection);

            for (int i = 0; i < secilenFaturaIdleri.Count; i++)
                faturaCmd.Parameters.AddWithValue($"@fid{i}", secilenFaturaIdleri[i]);

            var faturalar = new List<OtAcikFatura>();
            using (var r = faturaCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    faturalar.Add(new OtAcikFatura
                    {
                        Id = r.GetInt32(0),
                        CariKart = r.GetString(1),
                        FaturaNo = r.GetString(2),
                        Bakiye = r.GetDecimal(3)
                    });
                }
            }

            if (faturalar.Count != secilenFaturaIdleri.Count)
                throw new InvalidOperationException("Seçilen faturalar bulunamadı.");

            var bankaCmd = new MySqlCommand(
                "SELECT sube_adi, iban FROM prs_ot_bankalar WHERE id = @id", connection);
            bankaCmd.Parameters.AddWithValue("@id", bankaId);
            using (var r = bankaCmd.ExecuteReader())
            {
                if (r.Read())
                {
                    talimat.BankaSubeAdi = r.GetString(0);
                    talimat.BankaIBAN = r.GetString(1);
                }
                else
                {
                    throw new InvalidOperationException("Seçilen banka kaydı bulunamadı. Lütfen önce bankayı tanımlayın veya farklı bir banka seçin.");
                }
            }

            decimal toplamTutar = 0;
            int toplamAdet = 0;

            foreach (var grup in faturalar.GroupBy(f => f.CariKart))
            {
                var firmaCmd = new MySqlCommand(
                    "SELECT id, odeme_ismi, iban FROM prs_ot_firmalar WHERE cari_ismi = @cari LIMIT 1",
                    connection);
                firmaCmd.Parameters.AddWithValue("@cari", grup.Key);
                int firmaId; string odemeIsmi, firmaIBAN;
                using (var fr = firmaCmd.ExecuteReader())
                {
                    if (!fr.Read())
                        throw new InvalidOperationException($"'{grup.Key}' için IBAN kaydı bulunamadı.");
                    firmaId = fr.GetInt32(0);
                    odemeIsmi = fr.GetString(1);
                    firmaIBAN = fr.GetString(2);
                }

                var tutar = grup.Sum(f => f.Bakiye);
                var faturaNoListesi = string.Join(", ", grup.Select(f => f.FaturaNo));

                talimat.Satirlar.Add(new OtTalimatSatiri
                {
                    Id = 0,
                    TalimatId = 0,
                    FirmaId = firmaId,
                    FirmaOdemeIsmi = odemeIsmi,
                    FirmaIBAN = firmaIBAN,
                    Aciklama = $"FATURA NO: {faturaNoListesi}",
                    Tutar = tutar,
                    AcikFaturaIdleri = grup.Select(f => f.Id).ToList()
                });

                toplamTutar += tutar;
                toplamAdet++;
            }

            talimat.ToplamTutar = toplamTutar;
            talimat.ToplamAdet = toplamAdet;

            return talimat;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Talimat oluşturma hatası: {ex.Message}");
        }
        finally
        {
            connection.Close();
        }
    }

    // -----------------------------------------------------------------------
    // TALİMAT KAYDET (VERİTABANINA KAYIT)
    // -----------------------------------------------------------------------
    public async Task<OtTalimat?> TalimatKaydetAsync(
        OtTalimat geciciTalimat,
        List<int> secilenFaturaIdleri,
        int batchId = 0,
        int? taslakId = null,
        ManuelTalimatModel? manuelTalimat = null)
    {
        if (geciciTalimat == null)
            throw new InvalidOperationException("Geçersiz talimat verisi.");

        if (secilenFaturaIdleri == null ||
            (secilenFaturaIdleri.Count == 0 && (geciciTalimat.Satirlar == null || geciciTalimat.Satirlar.Count == 0)))
            throw new InvalidOperationException("Ödemeye dahil edilecek fatura seçilmedi.");

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        try
        {
            if (taslakId.HasValue)
            {
                var taslakKontrolCmd = new MySqlCommand(
                    "SELECT id FROM prs_ot_taslak_talimatlar WHERE id = @id FOR UPDATE",
                    connection, tx);
                taslakKontrolCmd.Parameters.AddWithValue("@id", taslakId.Value);
                var taslakVarMi = await taslakKontrolCmd.ExecuteScalarAsync();
                if (taslakVarMi == null || taslakVarMi == DBNull.Value)
                    throw new InvalidOperationException("Talimat taslağı bulunamadı veya daha önce tamamlandı.");
            }

            var faturalar = new List<OtAcikFatura>();
            if (secilenFaturaIdleri.Count > 0)
            {
                var inClause = string.Join(",", secilenFaturaIdleri.Select((_, i) => $"@fid{i}"));
                string faturaSql;
                if (batchId > 0)
                    faturaSql = $"SELECT id, cari_kart, fatura_no, bakiye FROM prs_ot_acik_faturalar WHERE import_batch_id = @batchId AND id IN ({inClause}) FOR UPDATE";
                else
                    faturaSql = $"SELECT id, cari_kart, fatura_no, bakiye FROM prs_ot_acik_faturalar WHERE id IN ({inClause}) FOR UPDATE";

                var faturaCmd = new MySqlCommand(faturaSql, connection, tx);
                if (batchId > 0)
                    faturaCmd.Parameters.AddWithValue("@batchId", batchId);
                for (int i = 0; i < secilenFaturaIdleri.Count; i++)
                    faturaCmd.Parameters.AddWithValue($"@fid{i}", secilenFaturaIdleri[i]);

                using (var r = await faturaCmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        faturalar.Add(new OtAcikFatura
                        {
                            Id = r.GetInt32(0),
                            CariKart = r.GetString(1),
                            FaturaNo = r.GetString(2),
                            Bakiye = r.GetDecimal(3)
                        });
                    }
                }

                if (faturalar.Count != secilenFaturaIdleri.Count)
                    throw new InvalidOperationException("Seçilen faturalar bulunamadı.");
            }

            var yil = DateTime.Now.Year;
            var siraBaslatCmd = new MySqlCommand(
                "INSERT IGNORE INTO prs_ot_talimat_siralari (yil, son_sira) VALUES (@yil, 0)", connection, tx);
            siraBaslatCmd.Parameters.AddWithValue("@yil", yil);
            await siraBaslatCmd.ExecuteNonQueryAsync();

            var siraCmd = new MySqlCommand(
                "UPDATE prs_ot_talimat_siralari SET son_sira = LAST_INSERT_ID(son_sira + 1) WHERE yil = @yil", connection, tx);
            siraCmd.Parameters.AddWithValue("@yil", yil);
            await siraCmd.ExecuteNonQueryAsync();

            var siraNo = Convert.ToInt32(await new MySqlCommand("SELECT LAST_INSERT_ID()", connection, tx).ExecuteScalarAsync());
            var talimatNo = $"G{DateTime.Now:yy}/{siraNo}";

            var bankaKontrolCmd = new MySqlCommand(
                "SELECT COUNT(1) FROM prs_ot_bankalar WHERE id = @id",
                connection, tx);
            bankaKontrolCmd.Parameters.AddWithValue("@id", geciciTalimat.BankaId);
            var bankaVarMi = Convert.ToInt32(await bankaKontrolCmd.ExecuteScalarAsync());
            if (bankaVarMi == 0)
                throw new InvalidOperationException("Seçilen banka kaydı bulunamadı. Lütfen bankayı yeniden seçin veya talimatı yeniden oluşturun.");

            var talimatEkleCmd = new MySqlCommand(
                @"INSERT INTO prs_ot_talimatlar
                  (talimat_no, tarih, banka_id, toplam_tutar, toplam_adet, hazirlayan_kullanici, durum)
                  VALUES (@no, @tarih, @banka, @toplamTutar, @toplamAdet, @hazirlayan, 'beklemede')",
                connection, tx);
            talimatEkleCmd.Parameters.AddWithValue("@no", talimatNo);
            talimatEkleCmd.Parameters.AddWithValue("@tarih", geciciTalimat.Tarih.Date);
            talimatEkleCmd.Parameters.AddWithValue("@banka", geciciTalimat.BankaId);
            talimatEkleCmd.Parameters.AddWithValue("@toplamTutar", geciciTalimat.ToplamTutar);
            talimatEkleCmd.Parameters.AddWithValue("@toplamAdet", geciciTalimat.ToplamAdet);
            talimatEkleCmd.Parameters.AddWithValue("@hazirlayan", geciciTalimat.HazirlayanKullanici);
            await talimatEkleCmd.ExecuteNonQueryAsync();
            var talimatId = (int)talimatEkleCmd.LastInsertedId;

            int? manuelBatchId = null;
            if (manuelTalimat?.Satirlar?.Count > 0)
            {
                var manuelBatchCmd = new MySqlCommand(
                    @"INSERT INTO prs_ot_import_batchlari (dosya_adi, yukleme_tarihi, satir_sayisi)
                      VALUES (@dosyaAdi, NOW(), @satirSayisi)",
                    connection, tx);
                manuelBatchCmd.Parameters.AddWithValue("@dosyaAdi", $"Manuel Talimat - {talimatNo}");
                manuelBatchCmd.Parameters.AddWithValue("@satirSayisi", manuelTalimat.Satirlar.Count);
                await manuelBatchCmd.ExecuteNonQueryAsync();
                manuelBatchId = (int)manuelBatchCmd.LastInsertedId;
            }

            foreach (var satir in geciciTalimat.Satirlar)
            {
                var satirEkleCmd = new MySqlCommand(
                    @"INSERT INTO prs_ot_talimat_satirlari (talimat_id, firma_id, aciklama, tutar)
                      VALUES (@tid, @fid, @aciklama, @tutar)",
                    connection, tx);
                satirEkleCmd.Parameters.AddWithValue("@tid", talimatId);
                satirEkleCmd.Parameters.AddWithValue("@fid", satir.FirmaId);
                satirEkleCmd.Parameters.AddWithValue("@aciklama", satir.Aciklama);
                satirEkleCmd.Parameters.AddWithValue("@tutar", satir.Tutar);
                await satirEkleCmd.ExecuteNonQueryAsync();
                var satirId = (int)satirEkleCmd.LastInsertedId;

                var ilgiliFaturaIds = new List<int>();
                if (manuelBatchId.HasValue)
                {
                    var manuelSatirlar = manuelTalimat!.Satirlar
                        .Where(s => s.FirmaId == satir.FirmaId)
                        .ToList();

                    var cariIsmiCmd = new MySqlCommand(
                        "SELECT cari_ismi FROM prs_ot_firmalar WHERE id = @firmaId",
                        connection, tx);
                    cariIsmiCmd.Parameters.AddWithValue("@firmaId", satir.FirmaId);
                    var cariIsmi = Convert.ToString(await cariIsmiCmd.ExecuteScalarAsync());
                    if (string.IsNullOrWhiteSpace(cariIsmi))
                        throw new InvalidOperationException("Manuel talimat firması bulunamadı.");

                    foreach (var manuelSatir in manuelSatirlar)
                    {
                        var tutarText = (manuelSatir.Tutar ?? string.Empty).Replace(',', '.');
                        if (!decimal.TryParse(tutarText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var tutar))
                            throw new InvalidOperationException("Manuel talimat tutarı geçersiz.");

                        var faturaEkleCmd = new MySqlCommand(
                            @"INSERT INTO prs_ot_acik_faturalar
                              (cari_kart, fatura_no, bakiye, odemeye_dahil_edildi, odeme_durumu, import_batch_id)
                              VALUES (@cariKart, @faturaNo, @bakiye, 1, 'odendi', @batchId)",
                            connection, tx);
                        faturaEkleCmd.Parameters.AddWithValue("@cariKart", cariIsmi);
                        faturaEkleCmd.Parameters.AddWithValue("@faturaNo", manuelSatir.FaturaAdi.Trim());
                        faturaEkleCmd.Parameters.AddWithValue("@bakiye", tutar);
                        faturaEkleCmd.Parameters.AddWithValue("@batchId", manuelBatchId.Value);
                        await faturaEkleCmd.ExecuteNonQueryAsync();
                        ilgiliFaturaIds.Add((int)faturaEkleCmd.LastInsertedId);
                    }
                }
                else
                {
                    ilgiliFaturaIds = satir.AcikFaturaIdleri?.Any() == true
                        ? satir.AcikFaturaIdleri
                        : faturalar.Where(f => f.CariKart == satir.FirmaOdemeIsmi).Select(f => f.Id).ToList();
                }

                foreach (var faturaId in ilgiliFaturaIds)
                {
                    var iliskiCmd = new MySqlCommand(
                        "INSERT INTO prs_ot_talimat_satiri_faturalari (talimat_satiri_id, acik_fatura_id) VALUES (@sid, @afid)",
                        connection, tx);
                    iliskiCmd.Parameters.AddWithValue("@sid", satirId);
                    iliskiCmd.Parameters.AddWithValue("@afid", faturaId);
                    await iliskiCmd.ExecuteNonQueryAsync();

                    if (manuelBatchId.HasValue)
                        continue;

                    var fatura = faturalar.FirstOrDefault(f => f.Id == faturaId);
                    if (fatura == null)
                        continue;

                    string updateSql;
                    if (batchId > 0)
                        updateSql = "UPDATE prs_ot_acik_faturalar SET odemeye_dahil_edildi = 1, odeme_durumu = 'odendi' WHERE id = @id AND import_batch_id = @batchId";
                    else
                        updateSql = "UPDATE prs_ot_acik_faturalar SET odemeye_dahil_edildi = 1, odeme_durumu = 'odendi' WHERE id = @id";

                    var updateCmd = new MySqlCommand(updateSql, connection, tx);
                    updateCmd.Parameters.AddWithValue("@id", fatura.Id);
                    if (batchId > 0)
                        updateCmd.Parameters.AddWithValue("@batchId", batchId);

                    await updateCmd.ExecuteNonQueryAsync();
                }
            }

            if (taslakId.HasValue)
            {
                var taslakSatirlariSilCmd = new MySqlCommand(
                    "DELETE FROM prs_ot_taslak_talimat_satirlari WHERE taslak_id = @id",
                    connection, tx);
                taslakSatirlariSilCmd.Parameters.AddWithValue("@id", taslakId.Value);
                await taslakSatirlariSilCmd.ExecuteNonQueryAsync();

                var taslakSilCmd = new MySqlCommand(
                    "DELETE FROM prs_ot_taslak_talimatlar WHERE id = @id",
                    connection, tx);
                taslakSilCmd.Parameters.AddWithValue("@id", taslakId.Value);
                if (await taslakSilCmd.ExecuteNonQueryAsync() != 1)
                    throw new InvalidOperationException("Talimat taslağı tamamlanamadı.");
            }

            await tx.CommitAsync();
            return await GetTalimatDetayAsync(talimatId);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // -----------------------------------------------------------------------
    // TALİMAT DETAY
    // -----------------------------------------------------------------------
    public async Task<OtTalimat?> GetTalimatDetayAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        var cmd = new MySqlCommand(
            @"SELECT t.id, t.talimat_no, t.tarih, t.banka_id, b.sube_adi, b.iban,
                     t.toplam_tutar, t.toplam_adet, t.hazirlayan_kullanici, 
                     t.onaylayan_kullanici, t.onay_tarihi, t.durum
              FROM prs_ot_talimatlar t
              LEFT JOIN prs_ot_bankalar b ON b.id = t.banka_id
              WHERE t.id = @id",
            connection);
        cmd.Parameters.AddWithValue("@id", id);

        OtTalimat? talimat = null;
        await using (var r = await cmd.ExecuteReaderAsync())
        {
            if (await r.ReadAsync())
            {
                talimat = new OtTalimat
                {
                    Id = r.GetInt32(0),
                    TalimatNo = r.GetString(1),
                    Tarih = r.GetDateTime(2),
                    BankaId = r.GetInt32(3),
                    BankaSubeAdi = r.IsDBNull(4) ? "" : r.GetString(4),
                    BankaIBAN = r.IsDBNull(5) ? "" : r.GetString(5),
                    ToplamTutar = r.GetDecimal(6),
                    ToplamAdet = r.GetInt32(7),
                    HazirlayanKullanici = r.GetString(8),
                    OnaylayanKullanici = r.IsDBNull(9) ? null : r.GetString(9),
                    OnayTarihi = r.IsDBNull(10) ? null : r.GetDateTime(10),
                    Durum = r.IsDBNull(11) ? "beklemede" : r.GetString(11),
                    Satirlar = new List<OtTalimatSatiri>()
                };
            }
        }

        if (talimat == null) return null;

        var satirCmd = new MySqlCommand(
            @"SELECT s.id, s.firma_id, f.odeme_ismi, f.iban, s.aciklama, s.tutar
              FROM prs_ot_talimat_satirlari s
              LEFT JOIN prs_ot_firmalar f ON f.id = s.firma_id
              WHERE s.talimat_id = @tid
              ORDER BY s.id",
            connection);
        satirCmd.Parameters.AddWithValue("@tid", id);
        await using var sr = await satirCmd.ExecuteReaderAsync();
        while (await sr.ReadAsync())
        {
            talimat.Satirlar.Add(new OtTalimatSatiri
            {
                Id = sr.GetInt32(0),
                FirmaId = sr.GetInt32(1),
                FirmaOdemeIsmi = sr.IsDBNull(2) ? "" : sr.GetString(2),
                FirmaIBAN = sr.IsDBNull(3) ? "" : sr.GetString(3),
                Aciklama = sr.GetString(4),
                Tutar = sr.GetDecimal(5)
            });
        }

        return talimat;
    }

    public async Task<OtTalimat?> TalimatSatiriSilAsync(int talimatId, int satirId)
    {
        if (talimatId <= 0 || satirId <= 0)
            throw new InvalidOperationException("Geçersiz talimat veya satır bilgisi.");

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var tx = await connection.BeginTransactionAsync();

        try
        {
            var satirKontrol = new MySqlCommand(
                "SELECT COUNT(1) FROM prs_ot_talimat_satirlari WHERE id = @satirId AND talimat_id = @talimatId",
                connection,
                tx);
            satirKontrol.Parameters.AddWithValue("@satirId", satirId);
            satirKontrol.Parameters.AddWithValue("@talimatId", talimatId);

            var satirVarMi = Convert.ToInt32(await satirKontrol.ExecuteScalarAsync());
            if (satirVarMi == 0)
                throw new InvalidOperationException("Silinecek ödeme satırı talimata ait değil.");

            var faturaIdList = new List<int>();
            var faturaIdCmd = new MySqlCommand(
                "SELECT acik_fatura_id FROM prs_ot_talimat_satiri_faturalari WHERE talimat_satiri_id = @satirId",
                connection,
                tx);
            faturaIdCmd.Parameters.AddWithValue("@satirId", satirId);

            await using (var faturaReader = await faturaIdCmd.ExecuteReaderAsync())
            {
                while (await faturaReader.ReadAsync())
                {
                    faturaIdList.Add(faturaReader.GetInt32(0));
                }
            }

            var deleteMappings = new MySqlCommand(
                "DELETE FROM prs_ot_talimat_satiri_faturalari WHERE talimat_satiri_id = @satirId",
                connection,
                tx);
            deleteMappings.Parameters.AddWithValue("@satirId", satirId);
            await deleteMappings.ExecuteNonQueryAsync();

            var deleteSatir = new MySqlCommand(
                "DELETE FROM prs_ot_talimat_satirlari WHERE id = @satirId AND talimat_id = @talimatId",
                connection,
                tx);
            deleteSatir.Parameters.AddWithValue("@satirId", satirId);
            deleteSatir.Parameters.AddWithValue("@talimatId", talimatId);
            await deleteSatir.ExecuteNonQueryAsync();

            if (faturaIdList.Count > 0)
            {
                var idClause = string.Join(",", faturaIdList.Select((_, index) => $"@fid{index}"));
                var remainingCheck = new MySqlCommand(
                    $@"SELECT DISTINCT acik_fatura_id
                       FROM prs_ot_talimat_satiri_faturalari
                       WHERE acik_fatura_id IN ({idClause})",
                    connection,
                    tx);

                for (var i = 0; i < faturaIdList.Count; i++)
                    remainingCheck.Parameters.AddWithValue($"@fid{i}", faturaIdList[i]);

                var remainingIds = new HashSet<int>();
                await using (var remainingReader = await remainingCheck.ExecuteReaderAsync())
                {
                    while (await remainingReader.ReadAsync())
                    {
                        remainingIds.Add(remainingReader.GetInt32(0));
                    }
                }

                var invoiceToUnmark = faturaIdList
                    .Where(faturaId => !remainingIds.Contains(faturaId))
                    .Distinct()
                    .ToList();

                if (invoiceToUnmark.Count > 0)
                {
                    var unmarkClause = string.Join(",", invoiceToUnmark.Select((_, index) => $"@uid{index}"));
                    var updateInvoices = new MySqlCommand(
                        $"UPDATE prs_ot_acik_faturalar SET odemeye_dahil_edildi = 0, odeme_durumu = 'bekliyor' WHERE id IN ({unmarkClause})",
                        connection,
                        tx);

                    for (var i = 0; i < invoiceToUnmark.Count; i++)
                        updateInvoices.Parameters.AddWithValue($"@uid{i}", invoiceToUnmark[i]);

                    await updateInvoices.ExecuteNonQueryAsync();
                }
            }

            var toplamTutarCmd = new MySqlCommand(
                "SELECT COALESCE(SUM(tutar), 0) FROM prs_ot_talimat_satirlari WHERE talimat_id = @talimatId",
                connection,
                tx);
            toplamTutarCmd.Parameters.AddWithValue("@talimatId", talimatId);
            var toplamTutar = Convert.ToDecimal(await toplamTutarCmd.ExecuteScalarAsync());

            var toplamAdetCmd = new MySqlCommand(
                "SELECT COUNT(1) FROM prs_ot_talimat_satirlari WHERE talimat_id = @talimatId",
                connection,
                tx);
            toplamAdetCmd.Parameters.AddWithValue("@talimatId", talimatId);
            var toplamAdet = Convert.ToInt32(await toplamAdetCmd.ExecuteScalarAsync());

            var talimatGuncelle = new MySqlCommand(
                "UPDATE prs_ot_talimatlar SET toplam_tutar = @toplamTutar, toplam_adet = @toplamAdet WHERE id = @talimatId",
                connection,
                tx);
            talimatGuncelle.Parameters.AddWithValue("@toplamTutar", toplamTutar);
            talimatGuncelle.Parameters.AddWithValue("@toplamAdet", toplamAdet);
            talimatGuncelle.Parameters.AddWithValue("@talimatId", talimatId);
            await talimatGuncelle.ExecuteNonQueryAsync();

            await tx.CommitAsync();
            return await GetTalimatDetayAsync(talimatId);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // -----------------------------------------------------------------------
    // BANKA YÖNETİMİ
    // -----------------------------------------------------------------------
    public async Task<List<OtBanka>> GetBankalarAsync()
    {
        var result = new List<OtBanka>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand(
            "SELECT id, sube_adi, iban FROM prs_ot_bankalar ORDER BY sube_adi", connection);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            result.Add(new OtBanka
            {
                Id = r.GetInt32(0),
                SubeAdi = r.GetString(1),
                IBAN = r.GetString(2)
            });
        }
        return result;
    }

    public async Task BankaKaydetAsync(OtBanka banka)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        MySqlCommand cmd = banka.Id == 0
            ? new MySqlCommand("INSERT INTO prs_ot_bankalar (sube_adi, iban) VALUES (@sube, @iban)", connection)
            : new MySqlCommand("UPDATE prs_ot_bankalar SET sube_adi = @sube, iban = @iban WHERE id = @id", connection);
        if (banka.Id != 0) cmd.Parameters.AddWithValue("@id", banka.Id);
        cmd.Parameters.AddWithValue("@sube", banka.SubeAdi);
        cmd.Parameters.AddWithValue("@iban", banka.IBAN);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task BankaSilAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand("DELETE FROM prs_ot_bankalar WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    // -----------------------------------------------------------------------
    // FİRMA YÖNETİMİ
    // -----------------------------------------------------------------------
    public async Task<List<OtFirma>> GetFirmalarAsync()
    {
        var result = new List<OtFirma>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        // Ensure email columns exist (backfill safe)
        await EnsureFirmaEmailColumnsAsync(connection);
        var cmd = new MySqlCommand(
            "SELECT id, cari_ismi, odeme_ismi, iban, aciklama, email, email_cc FROM prs_ot_firmalar ORDER BY cari_ismi", 
            connection);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            result.Add(new OtFirma
            {
                Id = r.GetInt32(0),
                CariIsmi = r.GetString(1),
                OdemeIsmi = r.GetString(2),
                IBAN = r.GetString(3),
                Aciklama = r.IsDBNull(4) ? null : r.GetString(4),
                Email = r.IsDBNull(5) ? string.Empty : r.GetString(5),
                EmailCc = r.IsDBNull(6) ? null : r.GetString(6)
            });
        }
        return result;
    }

    public async Task<List<OtFirma>> GetFirmalarByTalimatAsync(int talimatId)
    {
        var result = new List<OtFirma>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await EnsureFirmaEmailColumnsAsync(connection);

        var cmd = new MySqlCommand(
            @"SELECT DISTINCT f.id, f.cari_ismi, f.odeme_ismi, f.iban, f.aciklama, f.email, f.email_cc
              FROM prs_ot_talimat_satirlari s
              INNER JOIN prs_ot_firmalar f ON f.id = s.firma_id
              WHERE s.talimat_id = @talimatId
              ORDER BY f.cari_ismi",
            connection);
        cmd.Parameters.AddWithValue("@talimatId", talimatId);

        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            result.Add(new OtFirma
            {
                Id = r.GetInt32(0),
                CariIsmi = r.GetString(1),
                OdemeIsmi = r.GetString(2),
                IBAN = r.GetString(3),
                Aciklama = r.IsDBNull(4) ? null : r.GetString(4),
                Email = r.IsDBNull(5) ? string.Empty : r.GetString(5),
                EmailCc = r.IsDBNull(6) ? null : r.GetString(6)
            });
        }

        return result;
    }

    public async Task FirmaKaydetAsync(OtFirma firma)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        // Ensure columns before insert/update
        await EnsureFirmaEmailColumnsAsync(connection);
        MySqlCommand cmd = firma.Id == 0
            ? new MySqlCommand(
                "INSERT INTO prs_ot_firmalar (cari_ismi, odeme_ismi, iban, aciklama, email, email_cc) VALUES (@cari, @odeme, @iban, @aciklama, @email, @emailcc)",
                connection)
            : new MySqlCommand(
                "UPDATE prs_ot_firmalar SET cari_ismi = @cari, odeme_ismi = @odeme, iban = @iban, aciklama = @aciklama, email = @email, email_cc = @emailcc WHERE id = @id",
                connection);
        if (firma.Id != 0) cmd.Parameters.AddWithValue("@id", firma.Id);
        cmd.Parameters.AddWithValue("@cari", firma.CariIsmi);
        cmd.Parameters.AddWithValue("@odeme", firma.OdemeIsmi);
        cmd.Parameters.AddWithValue("@iban", firma.IBAN);
        cmd.Parameters.AddWithValue("@aciklama", firma.Aciklama ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(firma.Email) ? (object)DBNull.Value : firma.Email);
        cmd.Parameters.AddWithValue("@emailcc", string.IsNullOrWhiteSpace(firma.EmailCc) ? (object)DBNull.Value : firma.EmailCc);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task EnsureFirmaEmailColumnsAsync(MySqlConnection conn)
    {
        try
        {
            var columnQuery = @"
                SELECT COUNT(*)
                FROM information_schema.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND TABLE_NAME = 'prs_ot_firmalar'
                  AND COLUMN_NAME IN ('email', 'email_cc')";

            using var cmd = new MySqlCommand(columnQuery, conn);
            var existsCount = Convert.ToInt32(await cmd.ExecuteScalarAsync());

            if (existsCount < 2)
            {
                // Try adding missing columns individually
                try
                {
                    var alter1 = new MySqlCommand("ALTER TABLE prs_ot_firmalar ADD COLUMN email VARCHAR(255) NULL AFTER aciklama;", conn);
                    await alter1.ExecuteNonQueryAsync();
                }
                catch { }

                try
                {
                    var alter2 = new MySqlCommand("ALTER TABLE prs_ot_firmalar ADD COLUMN email_cc VARCHAR(1000) NULL AFTER email;", conn);
                    await alter2.ExecuteNonQueryAsync();
                }
                catch { }
            }
        }
        catch
        {
            // Ignore; admin should run migration if this fails
        }
    }

    public async Task FirmaSilAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        var cmd = new MySqlCommand("DELETE FROM prs_ot_firmalar WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }
}