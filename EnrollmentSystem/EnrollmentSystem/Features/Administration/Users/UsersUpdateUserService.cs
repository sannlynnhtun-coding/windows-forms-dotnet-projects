using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Name.IsNullOrEmpty()
            || request.Name == "Select"
            || request.Username.IsNullOrEmpty()
            || request.Username == "Select"
            || request.Password.IsNullOrEmpty()
            || request.Password == "Select"
            || request.Role.IsNullOrEmpty()
            || request.Role == "Select")
            return Result<UpdateUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE useraccounts SET ACCOUNT_NAME=@name,ACCOUNT_USERNAME=@username,ACCOUNT_PASSWORD=SHA(@password),ACCOUNT_TYPE=@role WHERE ACCOUNT_ID=@id",
                ("@id", request.Id),
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateUserResponse>.NotFoundError("Record not found.");

            return Result<UpdateUserResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
