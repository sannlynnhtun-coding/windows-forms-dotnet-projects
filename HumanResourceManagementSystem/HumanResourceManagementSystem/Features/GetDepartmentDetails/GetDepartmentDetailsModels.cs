using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetDepartmentDetails;

#region Data contracts

public sealed record GetDepartmentDetailsRequest(string Search);

public sealed record GetDepartmentDetailsResponse(DataTable Table);

#endregion
