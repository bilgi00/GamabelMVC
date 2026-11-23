using System.Globalization;
using gamabelmvc.Api.PRS;
using gamabelmvc.Services;
using MySqlConnector;

namespace gamabelmvc.Services.PRS.Api;

public sealed class PrsApiUserDirectoryService(
    DbConnectionFactory connectionFactory) : IPrsApiUserDirectoryService
{
    public async Task<IReadOnlyList<PrsApiDirectoryUserResponse>> GetUsersAsync(
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("""
            SELECT `Id`, `KullaniciAdi`, `AdSoyad`, `AktifMi`
            FROM `stok_sayim_kullanicilari`
            ORDER BY `AdSoyad`, `KullaniciAdi`
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var users = new List<PrsApiDirectoryUserResponse>();

        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(new PrsApiDirectoryUserResponse(
                reader.GetInt32("Id"),
                reader.GetString("KullaniciAdi"),
                reader.GetString("AdSoyad"),
                Convert.ToBoolean(reader["AktifMi"], CultureInfo.InvariantCulture)));
        }

        return users;
    }
}
