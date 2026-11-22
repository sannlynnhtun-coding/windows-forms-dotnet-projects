using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreateDepartment;

#region Data contracts

public sealed record CreateDepartmentRequest(string DEPID, string DepName, string DepHead, string DSC);

public sealed record CreateDepartmentResponse(int AffectedRows);

#endregion
