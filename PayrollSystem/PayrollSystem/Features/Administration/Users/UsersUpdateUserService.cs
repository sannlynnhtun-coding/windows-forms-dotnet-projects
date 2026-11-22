using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using PayrollSystem.Shared;

namespace PayrollSystem.Features.Administration.Users;

public sealed class UsersUpdateUserService(IDatabaseConnections connections)
{
    public Result<UpdateUserResponse> UpdateUser(UpdateUserRequest request)
    {
        #region Validate input

        if (!int.TryParse(request.Id, out int id) || id <= 0)
            return Result<UpdateUserResponse>.InvalidDataError("Select a user.");

        if (request.Name.IsNullOrEmpty() || request.Username.IsNullOrEmpty()
            || request.Password.IsNullOrZeroLength())
            return Result<UpdateUserResponse>.ValidationError("One of the box is empty. Data is required.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE user SET name=@name,username=@username,pass=SHA(@password) WHERE user_id=@id",
                ("@name", request.Name),
                ("@username", request.Username),
                ("@password", request.Password),
                ("@id", id));

            return command.ExecuteNonQuery() == 0 ? Result<UpdateUserResponse>.NotFoundError("User not found.") : Result<UpdateUserResponse>.Success(
                new(id),
                "Data has been updated in the database.");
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
