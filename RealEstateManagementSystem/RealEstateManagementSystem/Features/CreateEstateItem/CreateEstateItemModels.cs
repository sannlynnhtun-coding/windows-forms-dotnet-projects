using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.CreateEstateItem;

#region Data contracts

public sealed record CreateEstateItemRequest(
    string ConnectionString,
    string Id,
    string Name,
    string Group,
    string Company,
    string Unit,
    string Tax,
    string PurchaseRate,
    string SaleRate,
    string Mrp,
    string OpeningStock,
    string MinimumQuantity,
    string AlternateUnit,
    string ConversionFactor,
    bool MaintainBatch);

public sealed record CreateEstateItemResponse(int Id);

#endregion
