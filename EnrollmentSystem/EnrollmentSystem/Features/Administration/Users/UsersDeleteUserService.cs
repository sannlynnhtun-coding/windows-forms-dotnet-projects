using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Administration.Users;

public sealed class UsersDeleteUserService(IDatabaseConnections connections)
{
    public Result<DeleteUserResponse> DeleteUser(DeleteUserRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM useraccounts WHERE ACCOUNT_ID=@id",
                ("@id", request.Id));

            if (connection.Execute(command) == 0)
                return Result<DeleteUserResponse>.NotFoundError("Record not found.");

            return Result<DeleteUserResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
