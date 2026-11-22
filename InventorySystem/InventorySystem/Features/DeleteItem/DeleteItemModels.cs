using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.DeleteItem;

#region Data contracts

public sealed record DeleteItemRequest(string Id);

public sealed record DeleteItemResponse();

#endregion
