using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateDepartment;

#region Data contracts

public sealed record UpdateDepartmentRequest(string DEPID, string DepName, string DepHead, string DSC);

public sealed record UpdateDepartmentResponse(int AffectedRows);

#endregion
