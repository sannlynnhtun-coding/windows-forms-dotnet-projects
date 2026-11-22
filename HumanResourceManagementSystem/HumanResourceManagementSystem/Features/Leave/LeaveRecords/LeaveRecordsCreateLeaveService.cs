using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsCreateLeaveService(IDatabaseConnections connections)
{
    public Result<CreateLeaveResponse> CreateLeave(CreateLeaveRequest request)
    {
        #region Validate input

        if (request.LEAVEID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty()
            || request.TYPE.IsNullOrEmpty())
            return Result<CreateLeaveResponse>.ValidationError("Complete the required fields.");

        if (request.RESDATE < request.APPDATE)
            return Result<CreateLeaveResponse>.ValidationError("Return date must follow application date.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Leave_Details VALUES(@value0,@value1,@value2, @value3,@value4)",
                ("@value0", request.LEAVEID),
                ("@value1", request.EMPID),
                ("@value2", request.APPDATE),
                ("@value3", request.RESDATE),
                ("@value4", request.TYPE),
                ("@attid", request.LEAVEID),
                ("@Emp_Id", request.EMPID),
                ("@DateTime", request.APPDATE),
                ("@RsDateTime", request.RESDATE),
                ("@Status", request.TYPE));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateLeaveResponse>.NotFoundError("Record not found.");

            return Result<CreateLeaveResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<CreateLeaveResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateLeaveResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
