using System.Collections.Generic;
using System.Data;
using System;

namespace HumanResourceManagementSystem.Features.People.JobHistory;

#region CreateJobHistory contracts

public sealed record CreateJobHistoryRequest(
    string JBHID,
    string JBEMPID,
    DateTime JBJOINGDATE,
    DateTime JBRSGDATE,
    string JBTITLE,
    string COMMENT);

public sealed record CreateJobHistoryResponse(int AffectedRows);

#endregion

#region DeleteJobHistory contracts

public sealed record DeleteJobHistoryRequest(string JBEMPID);

public sealed record DeleteJobHistoryResponse(int AffectedRows);

#endregion

#region GetJobHistory contracts

public sealed record GetJobHistoryRequest();

public sealed record GetJobHistoryResponse(DataTable Table);

#endregion

#region GetJobHistoryDetails contracts

public sealed record GetJobHistoryDetailsRequest(string Search);

public sealed record GetJobHistoryDetailsResponse(DataTable Table);

#endregion

#region UpdateJobHistory contracts

public sealed record UpdateJobHistoryRequest(
    DateTime JBJOINGDATE,
    DateTime JBRSGDATE,
    string JBTITLE,
    string COMMENT,
    string JBHID,
    string JBEMPID);

public sealed record UpdateJobHistoryResponse(int AffectedRows);

#endregion
