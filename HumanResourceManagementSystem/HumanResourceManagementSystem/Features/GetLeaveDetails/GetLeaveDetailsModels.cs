using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetLeaveDetails;

#region Data contracts

public sealed record GetLeaveDetailsRequest(string Search);

public sealed record GetLeaveDetailsResponse(DataTable Table);

#endregion
