using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Administration.Users;

public sealed class UsersCreateLibraryUserService(IDatabaseConnections connections)
{
    public Result<CreateLibraryUserResponse> CreateLibraryUser(CreateLibraryUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength())
            return Result<CreateLibraryUserResponse>.ValidationError("Name, username, and password are required.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO tbluser (Fullname,User_name,Pass,UserRole,Status) VALUES (@name,@username,SHA1(@password),@role,'Active')",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role));
            int count = command.ExecuteNonQuery();

            return Result<CreateLibraryUserResponse>.Success(
                new(request.Username),
                "User has been saved in the database.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateLibraryUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateLibraryUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
