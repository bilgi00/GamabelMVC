using gamabelmvc.Api.PRS;

namespace gamabelmvc.Services.PRS.Api;

public interface IPrsApiAuthService
{
    Task<PrsApiLoginResponse?> LoginAsync(
        PrsApiLoginRequest request,
        CancellationToken cancellationToken);
}
