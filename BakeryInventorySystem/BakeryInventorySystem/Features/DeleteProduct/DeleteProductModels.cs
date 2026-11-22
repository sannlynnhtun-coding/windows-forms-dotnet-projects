using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.DeleteProduct;

#region Data contracts

public sealed record DeleteProductRequest(string Code);

public sealed record DeleteProductResponse();

#endregion
