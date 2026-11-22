using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetDepartmentChoices;

#region Data contracts

public sealed record GetDepartmentChoicesRequest();

public sealed record GetDepartmentChoicesResponse(DataTable Table);

#endregion
