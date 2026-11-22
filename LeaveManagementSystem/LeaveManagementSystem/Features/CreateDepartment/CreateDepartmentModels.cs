using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.CreateDepartment;

#region Data contracts

public sealed record CreateDepartmentRequest(string Name);

public sealed record CreateDepartmentResponse();

#endregion
