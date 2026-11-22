using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetItems;

#region Data contracts

public sealed record GetItemsRequest(string Search);

public sealed record GetItemsResponse(DataTable Table);

#endregion
