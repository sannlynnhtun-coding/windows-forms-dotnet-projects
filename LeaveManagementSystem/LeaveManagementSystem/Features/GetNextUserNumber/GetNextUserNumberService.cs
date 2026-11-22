using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.GetNextUserNumber;

public sealed class GetNextUserNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextUserNumberResponse> Execute(GetNextUserNumberRequest request)
    {
        #region Get Next User Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string id = Sequences.Read(connection, null, "user", clock);

            return id.IsNullOrZeroLength() ? Result<GetNextUserNumberResponse>.NotFoundError(
                "The user numbering counter is not configured.") : Result<GetNextUserNumberResponse>.Success(
                new(
                id));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetNextUserNumberResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetNextUserNumberResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
