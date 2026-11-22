using System.Collections.Generic;
using System.Data;
using System;

namespace InventorySystem.Features.Catalog.Items;

#region DeleteItem contracts

public sealed record DeleteItemRequest(string Id);

public sealed record DeleteItemResponse();

#endregion

#region GetItemDetails contracts

public sealed record GetItemDetailsRequest(string Id);

public sealed record GetItemDetailsResponse(DataTable Table);

#endregion

#region GetItems contracts

public sealed record GetItemsRequest(string Search);

public sealed record GetItemsResponse(DataTable Table);

#endregion

#region ReceiveStock contracts

public sealed record ReceiveStockRequest(
    string Id,
    string Name,
    string Description,
    string Category,
    string Price,
    string Unit,
    string Quantity);

public sealed record ReceiveStockResponse(string Id);

#endregion

#region UpdateItem contracts

public sealed record UpdateItemRequest(
    string Id,
    string Name,
    string Description,
    string Category,
    string Price,
    string Unit);

public sealed record UpdateItemResponse();

#endregion
