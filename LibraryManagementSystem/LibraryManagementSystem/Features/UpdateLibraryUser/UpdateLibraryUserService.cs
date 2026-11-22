using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.UpdateLibraryUser;

public sealed class UpdateLibraryUserService(IDatabaseConnections connections)
{
    public Result<UpdateLibraryUserResponse> Execute(UpdateLibraryUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength())
            return Result<UpdateLibraryUserResponse>.ValidationError("Name, username, and password are required.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdateLibraryUserResponse>.InvalidDataError("Select a user.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "UPDATE tbluser SET Fullname=@name,User_name=@username,Pass=SHA1(@password),UserRole=@role WHERE UserId=@id",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role),
                ("@id", id));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateLibraryUserResponse>.NotFoundError("User not found.");

            return Result<UpdateLibraryUserResponse>.Success(
                new(request.Username),
                "User has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateLibraryUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateLibraryUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
