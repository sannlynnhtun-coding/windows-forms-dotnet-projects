using Shared;
using System;
using System.Data;
using System.Linq;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Administration.Users;

public sealed class UsersCreateUserService(IDatabaseConnections connections)
{
    public Result<CreateUserResponse> CreateUser(CreateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength())
            return Result<CreateUserResponse>.ValidationError("One of the box is empty. Data is required.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO user (name,username,pass,type) VALUES (@name,@username,@password,@type)",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password.LegacyPasswordHash()),
                ("@type", request.UserType));

            connection.Execute(command);

            return Result<CreateUserResponse>.Success(new(request.Username), "Data has been saved in the database.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
