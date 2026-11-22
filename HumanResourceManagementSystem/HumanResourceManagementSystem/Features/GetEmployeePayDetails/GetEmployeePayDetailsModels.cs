using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetEmployeePayDetails;

#region Data contracts

public sealed record GetEmployeePayDetailsRequest(string Search);

public sealed record GetEmployeePayDetailsResponse(DataTable Table);

#endregion
