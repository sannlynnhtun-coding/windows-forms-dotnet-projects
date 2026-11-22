using Shared;
using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (request.UID.IsNullOrEmpty() || request.USERNAME.IsNullOrEmpty()
            || request.PASSWORD.IsNullOrEmpty())
            return Result<UpdateUserResponse>.ValidationError("Complete the required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE Login SET Login_id=@value0, Username=@value1 ,Password=@value2 WHERE  Login_id = @value3",
                ("@value0", request.UID),
                ("@value1", request.USERNAME),
                ("@value2", request.PASSWORD),
                ("@value3", request.UID),
                ("@uid", request.UID),
                ("@username", request.USERNAME),
                ("@password", request.PASSWORD));
            int count = command.ExecuteNonQuery();

            if (count == 0)
                return Result<UpdateUserResponse>.NotFoundError("Record not found.");

            return Result<UpdateUserResponse>.Success(new(count), "Saved successfully.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Result<UpdateUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
