using System.Collections.Generic;
using System.Data;
using System;

namespace RealEstateManagementSystem.Features.Catalog.Items;

#region CreateEstateItem contracts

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

#region DeleteEstateItem contracts

public sealed record DeleteEstateItemRequest(string ConnectionString, int Id);

public sealed record DeleteEstateItemResponse();

#endregion

#region GetEstateItemDetails contracts

public sealed record GetEstateItemDetailsRequest(string ConnectionString, int Id);

public sealed record GetEstateItemDetailsResponse(DataTable Table);

#endregion

#region GetEstateItems contracts

public sealed record GetEstateItemsRequest(string ConnectionString, string Name, string Company, string Group);

public sealed record GetEstateItemsResponse(DataTable Table);

#endregion

#region GetNextEstateItemNumber contracts

public sealed record GetNextEstateItemNumberRequest(string ConnectionString);

public sealed record GetNextEstateItemNumberResponse(int Id);

#endregion

#region UpdateEstateItem contracts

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
