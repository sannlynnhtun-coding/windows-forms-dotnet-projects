using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.DeleteEmployee;

#region Data contracts

public sealed record DeleteEmployeeRequest(string Id);

public sealed record DeleteEmployeeResponse(string Id);

#endregion
