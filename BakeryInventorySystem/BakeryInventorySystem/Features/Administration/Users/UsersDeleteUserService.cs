using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Administration.Users;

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
                "DELETE FROM tblUser WHERE USERID=@id",
                ("@id", request.Id));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteUserResponse>.NotFoundError("User not found.");

            return Result<DeleteUserResponse>.Success(new(), "User saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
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
