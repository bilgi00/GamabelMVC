using gamabelmvc.Api.PRS;
using gamabelmvc.Services;
using MySqlConnector;

namespace gamabelmvc.Services.PRS.Api;

public sealed class PrsApiBirimDirectoryService(
    DbConnectionFactory connectionFactory) : IPrsApiBirimDirectoryService
{
    public async Task<IReadOnlyList<PrsApiBirimResponse>> GetBirimlerAsync(
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = new MySqlCommand("""
            SELECT `id`, `birim_adi`
            FROM `birimler`
            ORDER BY `birim_adi`, `id`
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var birimler = new List<PrsApiBirimResponse>();

        while (await reader.ReadAsync(cancellationToken))
        {
            birimler.Add(new PrsApiBirimResponse(
                reader.GetInt32(0),
                reader.GetString(1)));
        }

        return birimler;
    }
}
