namespace BookstoreSales.Features.Business.BookstoreSales;

public sealed record BookstoreSalesItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowBookstoreSalesRequest;

public sealed record ShowBookstoreSalesResponse(
    IReadOnlyList<BookstoreSalesItemDto> Items);

public sealed record ExecuteBookstoreSalesRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteBookstoreSalesResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
