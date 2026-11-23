using gamabelmvc.Api.PRS;

namespace gamabelmvc.Services.PRS.Api;

public interface IPrsApiPersonelDirectoryService
{
    Task<IReadOnlyList<PrsApiPersonelResponse>> GetActivePersonellerAsync(
        CancellationToken cancellationToken);
}
