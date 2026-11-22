using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetJobHistory;

#region Data contracts

public sealed record GetJobHistoryRequest();

public sealed record GetJobHistoryResponse(DataTable Table);

#endregion
