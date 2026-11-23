using gamabelmvc.Api.PRS;

namespace gamabelmvc.Services.PRS.Api;

public interface IPrsApiUserDirectoryService
{
    Task<IReadOnlyList<PrsApiDirectoryUserResponse>> GetUsersAsync(
        CancellationToken cancellationToken);
}
