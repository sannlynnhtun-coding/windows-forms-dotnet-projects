using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.UpdateDepartment;

#region Data contracts

public sealed record UpdateDepartmentRequest(string Id, string Name);

public sealed record UpdateDepartmentResponse();

#endregion
