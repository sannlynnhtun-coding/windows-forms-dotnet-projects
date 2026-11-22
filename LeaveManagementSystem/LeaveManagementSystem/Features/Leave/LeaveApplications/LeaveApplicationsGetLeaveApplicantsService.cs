using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Leave.LeaveApplications;

public sealed class LeaveApplicationsGetLeaveApplicantsService(IDatabaseConnections connections)
{
    public Result<GetLeaveApplicantsResponse> GetLeaveApplicants(GetLeaveApplicantsRequest request)
    {
        #region Get Leave Applicants

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT EMPID FROM tblleaveinfo WHERE LEAVEDAYS>0 GROUP BY EMPID");

            return Result<GetLeaveApplicantsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLeaveApplicantsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLeaveApplicantsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
