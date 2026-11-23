using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace gamabelmvc.Services.PRS.Api;

internal static class PrsApiJwtSettings
{
    public const string Issuer = "gamabel-mobile-api";
    public const string Audience = "gamabel-mobile";
    private const string SigningKeyConfigurationPath = "PrsApi:Jwt:SigningKey";
    private const string LegacySigningKeyConfigurationPath = "MobileApi:Jwt:SigningKey";

    public static bool HasValidSigningKey(IConfiguration configuration)
    {
        var key = GetSigningKeyValue(configuration);
        return !string.IsNullOrWhiteSpace(key) && Encoding.UTF8.GetByteCount(key) >= 32;
    }

    public static SymmetricSecurityKey GetSigningKey(IConfiguration configuration)
    {
        return GetOptionalSigningKey(configuration)
            ?? throw new InvalidOperationException(
                $"{SigningKeyConfigurationPath} must be configured with at least 32 UTF-8 bytes.");
    }

    public static SymmetricSecurityKey? GetOptionalSigningKey(IConfiguration configuration)
    {
        var key = GetSigningKeyValue(configuration);
        return string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32
            ? null
            : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }

    private static string? GetSigningKeyValue(IConfiguration configuration) =>
        configuration[SigningKeyConfigurationPath]
        ?? configuration[LegacySigningKeyConfigurationPath];
}
