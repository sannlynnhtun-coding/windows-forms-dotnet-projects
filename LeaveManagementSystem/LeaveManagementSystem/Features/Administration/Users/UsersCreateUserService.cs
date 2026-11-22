using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Administration.Users;

public sealed class UsersCreateUserService(IDatabaseConnections connections, TimeProvider clock)
{
    public Result<CreateUserResponse> CreateUser(CreateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength()
            || request.Role.IsNullOrEmpty()
            || request.Role.Contains("Select"))
            return Result<CreateUserResponse>.ValidationError("All user fields are required.");

        if (request.Password != request.ConfirmPassword)
            return Result<CreateUserResponse>.ValidationError("Password does not match.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<CreateUserResponse>.InvalidDataError("The user number is invalid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            string next = connection.ReadYearlySequence(transaction, "user", clock, true);

            if (next != request.Id)
                return Result<CreateUserResponse>.DuplicateRecordError("User number changed. Refresh and retry.");

            using (var command = connection.CreateSqlCommand(
                transaction,
                "INSERT INTO tbluser (user_id,name,username,pass,type) VALUES (@id,@name,@username,SHA1(@password),@role)",
                ("@id", id),
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role)))
                if (command.ExecuteNonQuery() == 0)
                    return Result<CreateUserResponse>.NotFoundError("User not found.");

            connection.AdvanceSequence(transaction, "user");

            transaction.Commit();

            return Result<CreateUserResponse>.Success(new(id), "User has been saved in the database.");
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
