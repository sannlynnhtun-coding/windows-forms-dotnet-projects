using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.ReceiveStock;

#region Data contracts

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
