using Shared;
using System;
using System.Data;
using System.Linq;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Name.IsNullOrEmpty()
            || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrEmpty()
            || request.Role.IsNullOrEmpty())
            return Result<UpdateUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE tblUser SET U_NAME=@name,U_UNAME=@username,U_PASS=@password,U_TYPE=@role WHERE USERID=@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role));

            if (connection.Execute(command) == 0)
                return Result<UpdateUserResponse>.NotFoundError("User not found.");

            return Result<UpdateUserResponse>.Success(new(), "User saved.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
