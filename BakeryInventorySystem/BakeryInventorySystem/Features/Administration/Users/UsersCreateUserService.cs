using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Administration.Users;

public sealed class UsersCreateUserService(IDatabaseConnections connections)
{
    public Result<CreateUserResponse> CreateUser(CreateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrEmpty()
            || request.Role.IsNullOrEmpty())
            return Result<CreateUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO tblUser(U_NAME,U_UNAME,U_PASS,U_TYPE) VALUES(@name,@username,@password,@role)",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateUserResponse>.NotFoundError("User not found.");

            return Result<CreateUserResponse>.Success(new(), "User saved.");
        }
        catch (System.Data.OleDb.OleDbException ex)
        when (ex.Errors.Cast<System.Data.OleDb.OleDbError>().Any(error => error.NativeError == 3022))
        {
            return Result<CreateUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
