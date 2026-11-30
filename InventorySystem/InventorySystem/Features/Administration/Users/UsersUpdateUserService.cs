using Shared;
using System;
using System.Data;
using System.Linq;
using InventorySystem.Shared;

namespace InventorySystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrEmpty()
            || request.Role.IsNullOrEmpty()
            || request.Id.IsNullOrEmpty())
            return Result<UpdateUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "UPDATE user SET name=@name,user_name=@username,pass=@password,type=@role WHERE user_id=@id",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password.LegacyPasswordHash()),
                ("@role", request.Role),
                ("@id", request.Id));
            int changed = connection.Execute(command);

            if (changed == 0)
                return Result<UpdateUserResponse>.NotFoundError("Record not found.");

            return Result<UpdateUserResponse>.Success(new(), "Saved successfully.");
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
