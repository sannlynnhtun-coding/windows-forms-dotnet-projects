using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.People.Departments;

#region CreateDepartment contracts

public sealed record CreateDepartmentRequest(string DEPID, string DepName, string DepHead, string DSC);

public sealed record CreateDepartmentResponse(int AffectedRows);

#endregion

#region DeleteDepartment contracts

public sealed record DeleteDepartmentRequest(string DEPID);

public sealed record DeleteDepartmentResponse(int AffectedRows);

#endregion

#region FindDepartments contracts

public sealed record FindDepartmentsRequest(string DepName);

public sealed record FindDepartmentsResponse(DataTable Table);

#endregion

#region GetDepartmentDetails contracts

public sealed record GetDepartmentDetailsRequest(string Search);

public sealed record GetDepartmentDetailsResponse(DataTable Table);

#endregion

#region GetDepartments contracts

public sealed record GetDepartmentsRequest();

public sealed record GetDepartmentsResponse(DataTable Table);

#endregion

#region UpdateDepartment contracts

public sealed record UpdateDepartmentRequest(string DEPID, string DepName, string DepHead, string DSC);

public sealed record UpdateDepartmentResponse(int AffectedRows);

#endregion
