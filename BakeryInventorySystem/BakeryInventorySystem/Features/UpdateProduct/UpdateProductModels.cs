using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.UpdateProduct;

#region Data contracts

public sealed record UpdateProductRequest(string Code, string Name, string Description, string Category, string Price);

public sealed record UpdateProductResponse();

#endregion
