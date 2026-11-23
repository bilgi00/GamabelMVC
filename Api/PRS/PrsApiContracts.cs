using System.ComponentModel.DataAnnotations;

namespace gamabelmvc.Api.PRS;

/// <summary>Credentials used to obtain a short-lived PRS API bearer token.</summary>
public sealed record PrsApiLoginRequest
{
    [Required, StringLength(50)]
    public required string Username { get; init; }

    [Required, StringLength(200)]
    public required string Password { get; init; }
}

/// <summary>Public identity information returned after a successful login.</summary>
public sealed record PrsApiUserResponse(int Id, string Username, string FullName, string Role);

/// <summary>A safe user-directory entry; password data is never included.</summary>
public sealed record PrsApiDirectoryUserResponse(
    int Id,
    string Username,
    string FullName,
    bool IsActive);

/// <summary>Bearer token and identity returned after a successful login.</summary>
public sealed record PrsApiLoginResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    PrsApiUserResponse User);

/// <summary>A stock-count session visible to the PRS API.</summary>
public sealed record PrsApiCountResponse(
    int Id,
    string Name,
    string Status,
    DateTimeOffset OpenedAt,
    DateTimeOffset? ClosedAt,
    string CreatedBy);

/// <summary>A product in the active product catalog.</summary>
public sealed record PrsApiProductResponse(
    int Id,
    string Name,
    string? Barcode,
    string Unit,
    string? Company,
    bool IsActive);

/// <summary>System-stock information for a product in a stock-count session.</summary>
public sealed record PrsApiSystemStockResponse(
    int Id,
    int CountId,
    string? StockCode,
    string? ReferenceCode,
    string Barcode,
    string ProductName,
    decimal? IncomingQuantity,
    decimal? OutgoingQuantity,
    decimal SystemStock,
    string? Unit,
    decimal? PurchasePrice,
    decimal? SalesPrice,
    string? PieceType);

/// <summary>A recorded movement in a stock-count session.</summary>
public sealed record PrsApiMovementResponse(
    int Id,
    int CountId,
    Guid? Uuid,
    string Barcode,
    string ProductName,
    decimal Quantity,
    string Username,
    DateTimeOffset OccurredAt,
    string? Comment,
    string Source,
    bool IsNewProduct);

/// <summary>Active personnel fields returned by the PRS API.</summary>
public sealed record PrsApiPersonelResponse(
    string PerNo,
    string Ad,
    string Soyad,
    string Gorev,
    string BirimAdi);

/// <summary>Unit fields returned by the PRS API.</summary>
public sealed record PrsApiBirimResponse(int Id, string BirimAdi);
