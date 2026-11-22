using System;
using System.Data;
using System.Collections.Generic;


namespace InventorySystem.Features.GetItemDetails;

#region Data contracts

public sealed record GetItemDetailsRequest(string Id);

public sealed record GetItemDetailsResponse(DataTable Table);

#endregion
