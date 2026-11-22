using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsDeleteLeaveService(IDatabaseConnections connections)
{
    public Result<DeleteLeaveResponse> DeleteLeave(DeleteLeaveRequest request)
    {
        #region Validate input

        if (request.LEAVEID.IsNullOrEmpty())
            return Result<DeleteLeaveResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM Leave_Details  WHERE (Leave_Id = @value0)",
                ("@value0", request.LEAVEID),
                ("@leave", request.LEAVEID));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<DeleteLeaveResponse>.NotFoundError("Record not found.");

            return Result<DeleteLeaveResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<DeleteLeaveResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteLeaveResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
