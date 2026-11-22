using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Shared.EmploymentLookups;

#region GetDepartmentChoices contracts

public sealed record GetDepartmentChoicesRequest();

public sealed record GetDepartmentChoicesResponse(DataTable Table);

#endregion

#region GetEmployeeChoices contracts

public sealed record GetEmployeeChoicesRequest();

public sealed record GetEmployeeChoicesResponse(DataTable Table);

#endregion
