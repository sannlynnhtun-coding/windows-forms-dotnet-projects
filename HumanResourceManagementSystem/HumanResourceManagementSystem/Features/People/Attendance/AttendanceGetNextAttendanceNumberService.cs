using Shared;
using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.People.Attendance;

public sealed class AttendanceGetNextAttendanceNumberService(IDatabaseConnections connections)
{
    public Result<GetNextAttendanceNumberResponse> GetNextAttendanceNumber(GetNextAttendanceNumberRequest request)
    {
        #region Get Next Attendance Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(null, "SELECT MAX(Att_Id) FROM Att_Details");
            string current = Convert.ToString(connection.ExecuteScalar(command));
            int next = current.IsNullOrZeroLength() ? 1 : checked(int.Parse(current.Substring(1)) + 1);

            return Result<GetNextAttendanceNumberResponse>.Success(new("A" + next.ToString("D5")));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextAttendanceNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextAttendanceNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
