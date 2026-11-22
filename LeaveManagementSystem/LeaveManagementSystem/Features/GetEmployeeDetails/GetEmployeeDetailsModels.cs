using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetEmployeeDetails;

#region Data contracts

public sealed record GetEmployeeDetailsRequest(string Id);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion
