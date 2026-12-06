namespace WarehouseControl.Features.Catalog.Products;

#region Product maintenance contracts

public sealed record SaveProductRequest(bool IsNew, string Sku, string Name, string Threshold, bool Active);

#endregion
