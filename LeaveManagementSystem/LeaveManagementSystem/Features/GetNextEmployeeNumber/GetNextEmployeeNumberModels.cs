using System;
using System.Data;
using System.Collections.Generic;


namespace LeaveManagementSystem.Features.GetNextEmployeeNumber;

#region Data contracts

public sealed record GetNextEmployeeNumberRequest();

public sealed record GetNextEmployeeNumberResponse(string Id);

#endregion
