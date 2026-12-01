namespace GroceryScanner.Features.Business.GroceryScanner;

public sealed record GroceryScannerItemDto(
    string ItemId,
    string Name,
    long UnitPriceMinor,
    int Quantity);

public sealed record ShowGroceryScannerRequest;

public sealed record ShowGroceryScannerResponse(
    IReadOnlyList<GroceryScannerItemDto> Items);

public sealed record ExecuteGroceryScannerRequest(
    string ItemId,
    int Quantity);

public sealed record ExecuteGroceryScannerResponse(
    string OperationId,
    string ItemId,
    int Quantity,
    long TotalMinor);
