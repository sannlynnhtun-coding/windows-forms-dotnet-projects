using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Administration.Users;

public sealed class UsersCreateUserService(IDatabaseConnections connections)
{
    public Result<CreateUserResponse> CreateUser(CreateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Name == "Select"
            || request.Username.IsNullOrEmpty()
            || request.Username == "Select"
            || request.Password.IsNullOrEmpty()
            || request.Password == "Select"
            || request.Role.IsNullOrEmpty()
            || request.Role == "Select")
            return Result<CreateUserResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "INSERT INTO useraccounts(ACCOUNT_NAME,ACCOUNT_USERNAME,ACCOUNT_PASSWORD,ACCOUNT_TYPE) VALUES(@name,@username,SHA(@password),@role)",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateUserResponse>.NotFoundError("Record not found.");

            return Result<CreateUserResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
