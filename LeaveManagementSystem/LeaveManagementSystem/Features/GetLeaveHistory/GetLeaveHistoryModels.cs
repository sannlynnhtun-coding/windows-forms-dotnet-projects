using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetLeaveHistory;

#region Data contracts

public sealed record GetLeaveHistoryRequest(string Search);

public sealed record GetLeaveHistoryResponse(DataTable Table);

#endregion
