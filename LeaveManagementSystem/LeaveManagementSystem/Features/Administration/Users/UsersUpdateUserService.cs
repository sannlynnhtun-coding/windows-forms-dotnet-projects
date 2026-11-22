using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength()
            || request.Role.IsNullOrEmpty()
            || request.Role.Contains("Select"))
            return Result<UpdateUserResponse>.ValidationError("All user fields are required.");

        if (request.Password != request.ConfirmPassword)
            return Result<UpdateUserResponse>.ValidationError("Password does not match.");

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdateUserResponse>.InvalidDataError("The user number is invalid.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var command = connection.CreateSqlCommand(
                transaction,
                "UPDATE tbluser SET name=@name,username=@username,pass=SHA1(@password),type=@role WHERE user_id=@id",
                ("@id", id),
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@role", request.Role)))
                if (command.ExecuteNonQuery() == 0)
                    return Result<UpdateUserResponse>.NotFoundError("User not found.");

            transaction.Commit();

            return Result<UpdateUserResponse>.Success(new(id), "User has been saved in the database.");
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
