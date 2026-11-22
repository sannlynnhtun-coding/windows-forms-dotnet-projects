using System.Collections.Generic;
using System.Data;
using System;

namespace LeaveManagementSystem.Shared.EmploymentLookups;

#region GetDepartments contracts

public sealed record GetDepartmentsRequest();

public sealed record GetDepartmentsResponse(DataTable Table);

#endregion

#region GetPositions contracts

public sealed record GetPositionsRequest();

public sealed record GetPositionsResponse(DataTable Table);

#endregion
