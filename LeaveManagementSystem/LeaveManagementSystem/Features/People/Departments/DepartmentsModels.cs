using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Features.People.Departments;

#region CreateDepartment contracts

public sealed record CreateDepartmentRequest(string Name);

public sealed record CreateDepartmentResponse();

#endregion

#region DeleteDepartment contracts

public sealed record DeleteDepartmentRequest(string Id);

public sealed record DeleteDepartmentResponse();

#endregion

#region UpdateDepartment contracts

public sealed record UpdateDepartmentRequest(string Id, string Name);

public sealed record UpdateDepartmentResponse();

#endregion
