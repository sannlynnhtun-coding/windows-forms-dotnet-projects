using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.FindDepartments;

#region Data contracts

public sealed record FindDepartmentsRequest(string DepName);

public sealed record FindDepartmentsResponse(DataTable Table);

#endregion
