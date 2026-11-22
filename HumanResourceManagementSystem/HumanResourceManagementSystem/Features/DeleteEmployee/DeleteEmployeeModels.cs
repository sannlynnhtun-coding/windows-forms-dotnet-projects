using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeleteEmployee;

#region Data contracts

public sealed record DeleteEmployeeRequest(string NIC);

public sealed record DeleteEmployeeResponse(int AffectedRows);

#endregion
