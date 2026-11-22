namespace BusinessPracticeSystem.Features.Catalog.CatalogMaintenance;

#region Immutable contracts

public sealed record CatalogProductView(
    string ProductId,
    string Sku,
    string Name,
    string Unit,
    decimal Price,
    string Category,
    bool Active,
    long Revision,
    decimal Quantity);

public sealed record ShowCatalogMaintenanceRequest(string ScopeId);

public sealed record ShowCatalogMaintenanceResponse(IReadOnlyList<CatalogProductView> Products);

public sealed record GetPracticeProductsRequest(
    string ScopeId,
    string Search = "",
    string Category = "",
    bool ActiveOnly = false);

public sealed record GetPracticeProductsResponse(IReadOnlyList<CatalogProductView> Products);

public sealed record SavePracticeProductRequest(
    string ScopeId,
    string OperationId,
    string? ProductId,
    long ExpectedRevision,
    string Sku,
    string Name,
    string Unit,
    decimal Price,
    string Category,
    bool Active);

public sealed record SavePracticeProductResponse(string ProductId, long Revision);

public sealed record SavePracticeBarcodeRequest(string ScopeId, string OperationId, string ProductId, string Barcode);

public sealed record SavePracticeBarcodeResponse(string ProductId, long Revision);

#endregion
