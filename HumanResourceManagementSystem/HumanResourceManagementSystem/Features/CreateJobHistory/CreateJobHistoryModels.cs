using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.CreateJobHistory;

#region Data contracts

public sealed record CreateJobHistoryRequest(
    string JBHID,
    string JBEMPID,
    DateTime JBJOINGDATE,
    DateTime JBRSGDATE,
    string JBTITLE,
    string COMMENT);

public sealed record CreateJobHistoryResponse(int AffectedRows);

#endregion
