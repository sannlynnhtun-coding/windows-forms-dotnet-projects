using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsGetLeaveDetailsService(IDatabaseConnections connections)
{
    public Result<GetLeaveDetailsResponse> GetLeaveDetails(GetLeaveDetailsRequest request)
    {
        #region Get Leave Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT Emp_Details.Emp_Id, Leave_Details.Leave_Id, Leave_Details.Emp_Id, Leave_Details.App_Date,Leave_Details.Res_Date, Leave_Details.Type FROM  Leave_Details INNER JOIN  Emp_Details ON Leave_Details.Emp_Id = Emp_Details.Emp_Id  WHERE  Leave_Details.Leave_Id = @value0",
                ("@value0", request.Search));

            if (table.Rows.Count == 0)
                return Result<GetLeaveDetailsResponse>.NotFoundError("No matching record.");

            return Result<GetLeaveDetailsResponse>.Success(new(table));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<GetLeaveDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLeaveDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
