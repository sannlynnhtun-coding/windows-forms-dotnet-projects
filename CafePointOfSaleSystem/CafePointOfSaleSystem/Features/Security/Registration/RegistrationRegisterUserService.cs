using Shared;
using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Security.Registration;

public sealed class RegistrationRegisterUserService(IDatabaseConnections connections)
{
    public Result<RegisterUserResponse> RegisterUser(RegisterUserRequest request)
    {
        #region Validate input

        if (request.Username.IsNullOrEmpty() || request.Password.IsNullOrZeroLength())
            return Result<RegisterUserResponse>.ValidationError("Username and password must be filled out.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction();

            if (connection.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM tblUsers WHERE userName = @Username",
                new
                {
                    request.Username
                },
                transaction) > 0)
                return Result<RegisterUserResponse>.DuplicateRecordError(
                    "Username already exists, please pick another one.");

            connection.Execute(
                """
                INSERT INTO tblUsers (userName, password, name, surname, email)
                VALUES (@Username, @Password, @Name, @Surname, @Email)
                """,
                request,
                transaction);

            transaction.Commit();

            return Result<RegisterUserResponse>.Success(new(request.Username), "Successfully registered");
        }
        catch (Exception ex)
        {
            return Result<RegisterUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
