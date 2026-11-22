using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using InventorySystem.Shared;

namespace InventorySystem.Features.Administration.Users;

public sealed class UsersDeleteUserService(IDatabaseConnections connections)
{
    public Result<DeleteUserResponse> DeleteUser(DeleteUserRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty())
            return Result<DeleteUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "DELETE FROM user WHERE user_id=@id",
                ("@id", request.Id));
            int changed = command.ExecuteNonQuery();

            if (changed == 0)
                return Result<DeleteUserResponse>.NotFoundError("Record not found.");

            return Result<DeleteUserResponse>.Success(new(), "Saved successfully.");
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
