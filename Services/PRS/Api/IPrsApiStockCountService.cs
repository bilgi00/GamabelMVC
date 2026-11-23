using gamabelmvc.Api.PRS;

namespace gamabelmvc.Services.PRS.Api;

public interface IPrsApiStockCountService
{
    Task<IReadOnlyList<PrsApiCountResponse>> GetCountsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PrsApiProductResponse>> GetProductsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PrsApiSystemStockResponse>?> GetSystemStockAsync(
        int countId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<PrsApiMovementResponse>?> GetMovementsAsync(
        int countId,
        CancellationToken cancellationToken);
}
