using Shared;
using System;
using System.Data;
using System.Linq;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Administration.Users;

public sealed class UsersDeleteUserService(IDatabaseConnections connections)
{
    public Result<DeleteUserResponse> DeleteUser(DeleteUserRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeleteUserResponse>.InvalidDataError("Select a user.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(null, "DELETE FROM tbluser WHERE user_id=@id", ("@id", id));

            return connection.Execute(command) == 0 ? Result<DeleteUserResponse>.NotFoundError("User not found.") : Result<DeleteUserResponse>.Success(
                new(id),
                "User has been deleted in the database.");
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is 1555 or 2067)
        {
            return Result<DeleteUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
