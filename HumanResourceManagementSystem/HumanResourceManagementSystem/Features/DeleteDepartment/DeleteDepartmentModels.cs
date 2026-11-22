using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeleteDepartment;

#region Data contracts

public sealed record DeleteDepartmentRequest(string DEPID);

public sealed record DeleteDepartmentResponse(int AffectedRows);

#endregion
