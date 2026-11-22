namespace BusinessPracticeSystem.Shared.Catalog;

#region Data contracts

public sealed record CatalogProduct(
    string ProductId,
    string Sku,
    string Name,
    string Unit,
    long UnitPriceScaled,
    string Category,
    bool Active,
    long Revision,
    long QuantityScaled,
    long? ReorderQuantityScaled);

public sealed record CatalogProductInput(
    string ScopeId,
    string? ProductId,
    long ExpectedRevision,
    string Sku,
    string Name,
    string Unit,
    decimal Price,
    string Category,
    bool Active);

public sealed record CatalogIdentity(string Id, long Revision);

public sealed record CatalogParty(string Id, string Type, string Reference, string Name, long Revision);

public sealed record CatalogPartyInput(
    string ScopeId,
    string? PartyId,
    long ExpectedRevision,
    string Type,
    string Reference,
    string Name);

#endregion
