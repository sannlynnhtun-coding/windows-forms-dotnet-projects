namespace CafeBilling.Features.Catalog.Products;

#region Data contracts

public sealed record SaveVariantRequest(long VariantId, long PriceMinor, bool Available);

#endregion
