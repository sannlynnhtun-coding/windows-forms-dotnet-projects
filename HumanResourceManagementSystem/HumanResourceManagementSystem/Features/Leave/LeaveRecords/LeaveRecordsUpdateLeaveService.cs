using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsUpdateLeaveService(IDatabaseConnections connections)
{
    public Result<UpdateLeaveResponse> UpdateLeave(UpdateLeaveRequest request)
    {
        #region Validate input

        if (request.LEAVEID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty()
            || request.TYPE.IsNullOrEmpty())
            return Result<UpdateLeaveResponse>.ValidationError("Complete the required fields.");

        if (request.RESDATE < request.APPDATE)
            return Result<UpdateLeaveResponse>.ValidationError("Return date must follow application date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Leave_Details SET Emp_Id=@empid,App_Date=@appdate,Res_Date=@resdate,Type=@type WHERE (Leave_Id = @leave)",
                ("@leave", request.LEAVEID),
                ("@empid", request.EMPID),
                ("@appdate", request.APPDATE),
                ("@resdate", request.RESDATE),
                ("@type", request.TYPE));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateLeaveResponse>.NotFoundError("Record not found.");

            return Result<UpdateLeaveResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdateLeaveResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateLeaveResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
