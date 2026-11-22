using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.FindEmployees;

#region Data contracts

public sealed record FindEmployeesRequest(string NIC);

public sealed record FindEmployeesResponse(DataTable Table);

#endregion
