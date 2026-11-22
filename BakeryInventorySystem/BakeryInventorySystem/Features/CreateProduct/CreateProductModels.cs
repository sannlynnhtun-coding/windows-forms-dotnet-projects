using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.CreateProduct;

#region Data contracts

public sealed record CreateProductRequest(string Code, string Name, string Description, string Category, string Price);

public sealed record CreateProductResponse();

#endregion
