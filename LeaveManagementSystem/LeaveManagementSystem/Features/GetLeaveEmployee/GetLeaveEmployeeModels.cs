using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetLeaveEmployee;

#region Data contracts

public sealed record GetLeaveEmployeeRequest(string Id);

public sealed record GetLeaveEmployeeResponse(DataTable Table);

#endregion
