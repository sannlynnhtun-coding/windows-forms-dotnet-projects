using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.GetNextLeaveNumber;

public sealed class GetNextLeaveNumberService(IDatabaseConnections connections)
{
    public Result<GetNextLeaveNumberResponse> Execute(GetNextLeaveNumberRequest request)
    {
        #region Get Next Leave Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(connection, null, "SELECT MAX(Leave_Id) FROM Leave_Details");
            string current = Convert.ToString(command.ExecuteScalar());
            int next = current.IsNullOrZeroLength() ? 1 : checked(int.Parse(current.Substring(1)) + 1);

            return Result<GetNextLeaveNumberResponse>.Success(new("L" + next.ToString("D5")));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
