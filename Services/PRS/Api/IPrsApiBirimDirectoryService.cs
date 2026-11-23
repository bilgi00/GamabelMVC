using gamabelmvc.Api.PRS;

namespace gamabelmvc.Services.PRS.Api;

public interface IPrsApiBirimDirectoryService
{
    Task<IReadOnlyList<PrsApiBirimResponse>> GetBirimlerAsync(
        CancellationToken cancellationToken);
}
