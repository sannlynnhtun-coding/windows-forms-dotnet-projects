using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Features.Catalog.Products;

#region CreateProduct contracts

public sealed record CreateProductRequest(string Code, string Name, string Description, string Category, string Price);

public sealed record CreateProductResponse();

#endregion

#region DeleteProduct contracts

public sealed record DeleteProductRequest(string Code);

public sealed record DeleteProductResponse();

#endregion

#region GetNextProductNumber contracts

public sealed record GetNextProductNumberRequest();

public sealed record GetNextProductNumberResponse(string Id);

#endregion

#region GetProducts contracts

public sealed record GetProductsRequest(string Search);

public sealed record GetProductsResponse(DataTable Table);

#endregion

#region UpdateProduct contracts

public sealed record UpdateProductRequest(string Code, string Name, string Description, string Category, string Price);

public sealed record UpdateProductResponse();

#endregion
