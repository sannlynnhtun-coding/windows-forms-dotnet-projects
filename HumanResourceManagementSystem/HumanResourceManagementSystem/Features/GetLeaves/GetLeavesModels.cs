using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetLeaves;

#region Data contracts

public sealed record GetLeavesRequest();

public sealed record GetLeavesResponse(DataTable Table);

#endregion
