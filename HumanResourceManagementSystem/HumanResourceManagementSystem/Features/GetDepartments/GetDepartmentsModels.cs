using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetDepartments;

#region Data contracts

public sealed record GetDepartmentsRequest();

public sealed record GetDepartmentsResponse(DataTable Table);

#endregion
