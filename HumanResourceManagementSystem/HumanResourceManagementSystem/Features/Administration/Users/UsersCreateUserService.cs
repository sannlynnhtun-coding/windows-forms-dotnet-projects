using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Administration.Users;

public sealed class UsersCreateUserService(IDatabaseConnections connections)
{
    public Result<CreateUserResponse> CreateUser(CreateUserRequest request)
    {
        #region Validate input

        if (request.UID.IsNullOrEmpty() || request.UEID.IsNullOrEmpty()
            || request.USERNAME.IsNullOrEmpty()
            || request.PASSWORD.IsNullOrEmpty())
            return Result<CreateUserResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO Login VALUES(@value0,@value1, @value2 ,@value3)",
                ("@value0", request.UID),
                ("@value1", request.UEID),
                ("@value2", request.USERNAME),
                ("@value3", request.PASSWORD),
                ("@uid", request.UID),
                ("@ueid", request.UEID),
                ("@username", request.USERNAME),
                ("@password", request.PASSWORD));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<CreateUserResponse>.NotFoundError("Record not found.");

            return Result<CreateUserResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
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
