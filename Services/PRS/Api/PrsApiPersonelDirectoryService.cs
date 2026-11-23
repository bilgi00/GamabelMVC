using System.Globalization;
using gamabelmvc.Api.PRS;
using gamabelmvc.Services;
using MySqlConnector;

namespace gamabelmvc.Services.PRS.Api;

public sealed class PrsApiPersonelDirectoryService(
    DbConnectionFactory connectionFactory) : IPrsApiPersonelDirectoryService
{
    public async Task<IReadOnlyList<PrsApiPersonelResponse>> GetActivePersonellerAsync(
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("""
            SELECT `per_no`, `ad`, `soyad`, `per_statu`, `birim_adi`
            FROM `personeller`
            WHERE `aktif_mi` = 1
            ORDER BY `birim_adi`, `ad`, `soyad`
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var personeller = new List<PrsApiPersonelResponse>();

        while (await reader.ReadAsync(cancellationToken))
        {
            personeller.Add(new PrsApiPersonelResponse(
                ReadValue(reader, 0),
                ReadValue(reader, 1),
                ReadValue(reader, 2),
                ReadValue(reader, 3),
                ReadValue(reader, 4)));
        }

        return personeller;
    }

    private static string ReadValue(MySqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal)
            ? string.Empty
            : Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture)
                ?? string.Empty;
}
