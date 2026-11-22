using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetEmployeeChoices;

#region Data contracts

public sealed record GetEmployeeChoicesRequest();

public sealed record GetEmployeeChoicesResponse(DataTable Table);

#endregion
