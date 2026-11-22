using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsFindLeavesService(IDatabaseConnections connections)
{
    public Result<FindLeavesResponse> FindLeaves(FindLeavesRequest request)
    {
        #region Find Leaves

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT     Leave_Details.Leave_Id, Emp_Details.Full_Name, Leave_Details.App_Date,Leave_Details.Res_Date, Leave_Details.Type FROM   Leave_Details INNER JOIN Emp_Details ON Leave_Details.Emp_Id = Emp_Details.Emp_Id WHERE Leave_Id Like@value0 ",
                ("@value0", "%" + request.LEAVEID + "%"));

            return Result<FindLeavesResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<FindLeavesResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<FindLeavesResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
