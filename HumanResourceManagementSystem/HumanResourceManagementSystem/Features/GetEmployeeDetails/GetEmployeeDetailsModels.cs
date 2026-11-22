using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetEmployeeDetails;

#region Data contracts

public sealed record GetEmployeeDetailsRequest(string Search);

public sealed record GetEmployeeDetailsResponse(DataTable Table);

#endregion
