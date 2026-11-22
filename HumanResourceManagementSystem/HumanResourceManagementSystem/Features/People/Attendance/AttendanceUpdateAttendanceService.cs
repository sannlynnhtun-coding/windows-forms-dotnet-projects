using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Attendance;

public sealed class AttendanceUpdateAttendanceService(IDatabaseConnections connections)
{
    public Result<UpdateAttendanceResponse> UpdateAttendance(UpdateAttendanceRequest request)
    {
        #region Validate input

        if (request.ATTID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty()
            || request.STATUS.IsNullOrEmpty())
            return Result<UpdateAttendanceResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Att_Details SET Emp_Id = @emp_Id,Date_Time=@date,Status=@status  WHERE (Att_Id = @value0)",
                ("@value0", request.ATTID),
                ("@emp_Id", request.EMPID),
                ("@date", request.DATETIME),
                ("@status", request.STATUS));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateAttendanceResponse>.NotFoundError("Record not found.");

            return Result<UpdateAttendanceResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdateAttendanceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateAttendanceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
