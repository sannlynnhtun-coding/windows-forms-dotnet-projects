using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateItems;

#region Data contracts

public sealed record GetEstateItemsRequest(string ConnectionString, string Name, string Company, string Group);

public sealed record GetEstateItemsResponse(DataTable Table);

#endregion
