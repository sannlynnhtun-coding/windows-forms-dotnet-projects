using Shared;
using System;
using System.Data;
using System.Linq;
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

            var command = connection.Sql(
                null,
                "INSERT INTO Att_Details VALUES(@attid,@Emp_Id,@DateTime,@Status)",
                ("@attid", request.ATTID),
                ("@Emp_Id", request.EMPID),
                ("@DateTime", request.DATETIME),
                ("@Status", request.STATUS));
            int count = connection.Execute(command);

            if (count == 0)
                return Result<CreateAttendanceResponse>.NotFoundError("Record not found.");

            return Result<CreateAttendanceResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
