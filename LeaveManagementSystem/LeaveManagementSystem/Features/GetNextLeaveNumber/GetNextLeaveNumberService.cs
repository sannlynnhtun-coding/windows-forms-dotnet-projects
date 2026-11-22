using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetNextLeaveNumber;

public sealed class GetNextLeaveNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextLeaveNumberResponse> Execute(GetNextLeaveNumberRequest request)
    {
        #region Get Next Leave Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string id = Sequences.Read(connection, null, "applicationcode", clock);

            return id.IsNullOrZeroLength() ? Result<GetNextLeaveNumberResponse>.NotFoundError(
                "The applicationcode numbering counter is not configured.") : Result<GetNextLeaveNumberResponse>.Success(
                new(
                id));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
