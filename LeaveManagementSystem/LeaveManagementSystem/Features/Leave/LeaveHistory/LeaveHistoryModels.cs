using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.Leave.LeaveHistory;

#region GetLeaveHistory contracts

public sealed record GetLeaveHistoryRequest(string Search);

public sealed record GetLeaveHistoryResponse(DataTable Table);

#endregion
