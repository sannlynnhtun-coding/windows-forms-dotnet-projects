using System;
using System.Data;
using System.Collections.Generic;


namespace RealEstateManagementSystem.Features.GetEstateItemDetails;

#region Data contracts

public sealed record GetEstateItemDetailsRequest(string ConnectionString, int Id);

public sealed record GetEstateItemDetailsResponse(DataTable Table);

#endregion
