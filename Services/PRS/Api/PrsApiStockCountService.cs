using gamabelmvc.Api.PRS;
using gamabelmvc.Data;
using gamabelmvc.Services;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace gamabelmvc.Services.PRS.Api;

public sealed class PrsApiStockCountService(
    StokSayimDbContext dbContext,
    DbConnectionFactory connectionFactory) : IPrsApiStockCountService
{
    public async Task<IReadOnlyList<PrsApiCountResponse>> GetCountsAsync(
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.Sayimlar
            .AsNoTracking()
            .OrderByDescending(count => count.AcilisZamani)
            .Select(count => new
            {
                count.Id,
                count.Ad,
                count.Durum,
                count.AcilisZamani,
                count.KapanisZamani,
                count.OlusturanKullanici
            })
            .ToListAsync(cancellationToken);

        return rows.Select(count => new PrsApiCountResponse(
            count.Id,
            count.Ad,
            count.Durum,
            AsUtcOffset(count.AcilisZamani),
            count.KapanisZamani.HasValue ? AsUtcOffset(count.KapanisZamani.Value) : null,
            count.OlusturanKullanici)).ToList();
    }

    public async Task<IReadOnlyList<PrsApiProductResponse>> GetProductsAsync(
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("""
            SELECT `Id`, `Ad`, `Barkod`, `Birim`, `Firma`, `AktifMi`
            FROM `stk_Urun`
            WHERE `AktifMi` = TRUE
            ORDER BY `Ad`
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var products = new List<PrsApiProductResponse>();

        while (await reader.ReadAsync(cancellationToken))
        {
            products.Add(new PrsApiProductResponse(
                reader.GetInt32("Id"),
                reader.GetString("Ad"),
                reader["Barkod"] == DBNull.Value ? null : reader["Barkod"]?.ToString(),
                reader["Birim"]?.ToString() ?? "Adet",
                reader["Firma"] == DBNull.Value ? null : reader["Firma"]?.ToString(),
                reader.GetBoolean("AktifMi")));
        }

        return products;
    }

    public async Task<IReadOnlyList<PrsApiSystemStockResponse>?> GetSystemStockAsync(
        int countId,
        CancellationToken cancellationToken)
    {
        var countExists = await dbContext.Sayimlar
            .AsNoTracking()
            .AnyAsync(count => count.Id == countId, cancellationToken);
        if (!countExists)
            return null;

        return await dbContext.SayimSistemStoklari
            .AsNoTracking()
            .Where(stock => stock.SayimId == countId)
            .OrderBy(stock => stock.UrunAdi)
            .Select(stock => new PrsApiSystemStockResponse(
                stock.Id,
                stock.SayimId,
                stock.StokKodu,
                stock.ReferansKodu,
                stock.Barkod ?? string.Empty,
                stock.UrunAdi,
                stock.GirenMiktar,
                stock.CikanMiktar,
                stock.SistemStok,
                stock.Birim,
                stock.AlisFiyati,
                stock.SatisFiyati,
                stock.PCinsi))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PrsApiMovementResponse>?> GetMovementsAsync(
        int countId,
        CancellationToken cancellationToken)
    {
        var countExists = await dbContext.Sayimlar
            .AsNoTracking()
            .AnyAsync(count => count.Id == countId, cancellationToken);
        if (!countExists)
            return null;

        var movements = await dbContext.SayimHareketleri
            .AsNoTracking()
            .Where(movement => movement.SayimId == countId && !movement.Iptal)
            .OrderByDescending(movement => movement.Zaman)
            .Select(movement => new MovementRow(
                movement.Id,
                movement.SayimId,
                movement.MobileRequestId,
                movement.Barkod,
                movement.UrunAdi,
                movement.Miktar,
                movement.KullaniciAdi,
                movement.Zaman,
                movement.Aciklama,
                movement.Kaynak,
                movement.YeniUrunMu))
            .ToListAsync(cancellationToken);

        return movements.Select(ToResponse).ToList();
    }

    private static PrsApiMovementResponse ToResponse(MovementRow movement) =>
        new(
            movement.Id,
            movement.SayimId,
            movement.RequestId,
            movement.Barkod,
            movement.UrunAdi,
            movement.Miktar,
            movement.KullaniciAdi,
            AsUtcOffset(movement.Zaman),
            movement.Aciklama,
            movement.Kaynak,
            movement.YeniUrunMu);

    private sealed record MovementRow(
        int Id,
        int SayimId,
        Guid? RequestId,
        string Barkod,
        string UrunAdi,
        decimal Miktar,
        string KullaniciAdi,
        DateTime Zaman,
        string? Aciklama,
        string Kaynak,
        bool YeniUrunMu);

    private static DateTimeOffset AsUtcOffset(DateTime value) =>
        new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
