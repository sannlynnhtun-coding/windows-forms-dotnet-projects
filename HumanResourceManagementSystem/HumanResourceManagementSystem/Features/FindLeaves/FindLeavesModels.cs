using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.FindLeaves;

#region Data contracts

public sealed record FindLeavesRequest(string LEAVEID);

public sealed record FindLeavesResponse(DataTable Table);

#endregion
