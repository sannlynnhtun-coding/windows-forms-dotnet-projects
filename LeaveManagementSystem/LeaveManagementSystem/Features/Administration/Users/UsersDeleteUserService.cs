using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using var command = connection.CreateSqlCommand(null, "DELETE FROM tbluser WHERE user_id=@id", ("@id", id));

            return command.ExecuteNonQuery() == 0 ? Result<DeleteUserResponse>.NotFoundError("User not found.") : Result<DeleteUserResponse>.Success(
                new(id),
                "User has been deleted in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
