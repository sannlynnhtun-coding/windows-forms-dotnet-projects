using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Attendance;

public sealed class AttendanceCreateAttendanceService(IDatabaseConnections connections)
{
    public Result<CreateAttendanceResponse> CreateAttendance(CreateAttendanceRequest request)
    {
        #region Validate input

        if (request.ATTID.IsNullOrEmpty() || request.EMPID.IsNullOrEmpty()
            || request.STATUS.IsNullOrEmpty())
            return Result<CreateAttendanceResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Att_Details VALUES(@attid,@Emp_Id,@DateTime,@Status)",
                ("@attid", request.ATTID),
                ("@Emp_Id", request.EMPID),
                ("@DateTime", request.DATETIME),
                ("@Status", request.STATUS));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateAttendanceResponse>.NotFoundError("Record not found.");

            return Result<CreateAttendanceResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<CreateAttendanceResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateAttendanceResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
