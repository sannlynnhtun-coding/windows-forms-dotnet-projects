using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Administration.Users;

public sealed class UsersGetNextUserNumberService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<GetNextUserNumberResponse> GetNextUserNumber(GetNextUserNumberRequest request)
    {
        #region Get Next User Number

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            string id = connection.ReadYearlySequence(null, "user", clock);

            return id.IsNullOrZeroLength() ? Result<GetNextUserNumberResponse>.NotFoundError(
                "The user numbering counter is not configured.") : Result<GetNextUserNumberResponse>.Success(
                new(
                id));
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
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
