using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.GetJobHistoryDetails;

#region Data contracts

public sealed record GetJobHistoryDetailsRequest(string Search);

public sealed record GetJobHistoryDetailsResponse(DataTable Table);

#endregion
