using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.CalculateStockTotal;

#region Data contracts

public sealed record CalculateStockTotalRequest(string Price, string Quantity, string AvailableQuantity = "");

public sealed record CalculateStockTotalResponse(decimal Total, int? Remaining);

#endregion
