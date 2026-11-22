using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Administration.Users;

public sealed class UsersDeleteLibraryUserService(IDatabaseConnections connections)
{
    public Result<DeleteLibraryUserResponse> DeleteLibraryUser(DeleteLibraryUserRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<DeleteLibraryUserResponse>.InvalidDataError("Select a user.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(null, "DELETE FROM tbluser WHERE UserId=@id", ("@id", id));

            return command.ExecuteNonQuery() == 0 ? Result<DeleteLibraryUserResponse>.NotFoundError("User not found.") : Result<DeleteLibraryUserResponse>.Success(
                new(id),
                "User has been deleted in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteLibraryUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteLibraryUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
