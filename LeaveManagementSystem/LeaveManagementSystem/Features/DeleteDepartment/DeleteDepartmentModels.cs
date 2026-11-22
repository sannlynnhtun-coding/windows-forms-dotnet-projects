using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.DeleteDepartment;

#region Data contracts

public sealed record DeleteDepartmentRequest(string Id);

public sealed record DeleteDepartmentResponse();

#endregion
