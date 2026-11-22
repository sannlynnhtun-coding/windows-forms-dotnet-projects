using System;
using System.Data;
using System.Collections.Generic;


namespace HumanResourceManagementSystem.Features.UpdateJobHistory;

#region Data contracts

public sealed record UpdateJobHistoryRequest(
    DateTime JBJOINGDATE,
    DateTime JBRSGDATE,
    string JBTITLE,
    string COMMENT,
    string JBHID,
    string JBEMPID);

public sealed record UpdateJobHistoryResponse(int AffectedRows);

#endregion
