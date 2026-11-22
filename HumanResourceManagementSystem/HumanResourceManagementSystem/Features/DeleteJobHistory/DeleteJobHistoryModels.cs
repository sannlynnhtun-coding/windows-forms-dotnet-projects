using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.DeleteJobHistory;

#region Data contracts

public sealed record DeleteJobHistoryRequest(string JBEMPID);

public sealed record DeleteJobHistoryResponse(int AffectedRows);

#endregion
