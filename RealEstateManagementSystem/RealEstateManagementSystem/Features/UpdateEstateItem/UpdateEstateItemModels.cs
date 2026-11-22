using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.UpdateEstateItem;

#region Data contracts

public sealed record UpdateEstateItemRequest(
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

public sealed record UpdateEstateItemResponse(int Id);

#endregion
