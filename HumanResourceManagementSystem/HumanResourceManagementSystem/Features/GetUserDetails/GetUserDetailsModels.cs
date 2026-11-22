using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetUserDetails;

#region Data contracts

public sealed record GetUserDetailsRequest(string Search);

public sealed record GetUserDetailsResponse(DataTable Table);

#endregion
