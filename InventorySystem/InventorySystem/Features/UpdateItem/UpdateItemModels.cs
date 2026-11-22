using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.UpdateItem;

#region Data contracts

public sealed record UpdateItemRequest(
    string Id,
    string Name,
    string Description,
    string Category,
    string Price,
    string Unit);

public sealed record UpdateItemResponse();

#endregion
