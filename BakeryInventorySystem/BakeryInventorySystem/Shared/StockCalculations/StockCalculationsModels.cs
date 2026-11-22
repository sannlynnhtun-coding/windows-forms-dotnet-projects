using System.Collections.Generic;
using System.Data;
using System;

namespace BakeryInventorySystem.Shared.StockCalculations;

#region CalculateStockTotal contracts

public sealed record CalculateStockTotalRequest(string Price, string Quantity, string AvailableQuantity = "");

public sealed record CalculateStockTotalResponse(decimal Total, int? Remaining);

#endregion
