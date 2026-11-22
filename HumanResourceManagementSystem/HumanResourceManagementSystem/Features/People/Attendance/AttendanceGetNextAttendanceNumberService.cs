using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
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

            using var command = connection.CreateSqlCommand(null, "SELECT MAX(Att_Id) FROM Att_Details");
            string current = Convert.ToString(command.ExecuteScalar());
            int next = current.IsNullOrZeroLength() ? 1 : checked(int.Parse(current.Substring(1)) + 1);

            return Result<GetNextAttendanceNumberResponse>.Success(new("A" + next.ToString("D5")));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
