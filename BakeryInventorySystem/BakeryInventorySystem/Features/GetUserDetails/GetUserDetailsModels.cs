using System;
using System.Data;
using System.Collections.Generic;


namespace BakeryInventorySystem.Features.GetUserDetails;

#region Data contracts

public sealed record GetUserDetailsRequest(string Id);

public sealed record GetUserDetailsResponse(DataTable Table);

#endregion
