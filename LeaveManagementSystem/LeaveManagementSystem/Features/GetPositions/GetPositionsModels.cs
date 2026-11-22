using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetPositions;

#region Data contracts

public sealed record GetPositionsRequest();

public sealed record GetPositionsResponse(DataTable Table);

#endregion
