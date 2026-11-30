using Shared;
using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Administration.Users;

public sealed class UsersUpdateLibraryUserService(IDatabaseConnections connections)
{
    public Result<UpdateLibraryUserResponse> UpdateLibraryUser(UpdateLibraryUserRequest request)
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

            var command = connection.Sql(
                null,
                "UPDATE tbluser SET Fullname=@name,User_name=@username,Pass=@password,UserRole=@role WHERE UserId=@id",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password.LegacyPasswordHash()),
                ("@role", request.Role),
                ("@id", id));
            int count = connection.Execute(command);

            if (count == 0)
                return Result<UpdateLibraryUserResponse>.NotFoundError("User not found.");

            return Result<UpdateLibraryUserResponse>.Success(
                new(request.Username),
                "User has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
