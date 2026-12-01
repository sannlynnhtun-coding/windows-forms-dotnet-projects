using Shared;
using System;
using System.Data;
using System.Linq;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Leave.LeaveRecords;

public sealed class LeaveRecordsGetNextLeaveNumberService(IDatabaseConnections connections)
{
    public Result<GetNextLeaveNumberResponse> GetNextLeaveNumber(GetNextLeaveNumberRequest request)
    {
        #region Get Next Leave Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(null, "SELECT MAX(Leave_Id) FROM Leave_Details");
            string current = Convert.ToString(connection.ExecuteScalar(command));
            int next = current.IsNullOrZeroLength() ? 1 : checked(int.Parse(current.Substring(1)) + 1);

            return Result<GetNextLeaveNumberResponse>.Success(new("L" + next.ToString("D5")));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetNextLeaveNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextLeaveNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
