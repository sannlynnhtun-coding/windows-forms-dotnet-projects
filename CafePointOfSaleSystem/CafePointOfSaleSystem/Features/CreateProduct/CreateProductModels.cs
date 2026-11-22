using System.Collections.Generic;


namespace CafePointOfSaleSystem.Features.CreateProduct;

#region Data contracts

public sealed record CreateProductRequest(string Name, string Price, int? CategoryId, byte[] Image);

public sealed record CreateProductResponse(int ProductId);

#endregion
