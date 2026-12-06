using Shared;
using System.Linq;
using System;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem.Features.Security.SignIn;

public sealed class SignInAuthenticateUserService(IDatabaseConnections connections)
{
    public Result<AuthenticateUserResponse> AuthenticateUser(AuthenticateUserRequest request)
    {
        #region Validate input

        if (request.Username.IsNullOrEmpty() || request.Password.IsNullOrZeroLength())
            return Result<AuthenticateUserResponse>.ValidationError("Please enter username and password.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection(request.CompanyConnectionString);
            const string sql = "SELECT USERNAME FROM LOGIN WHERE USERNAME=@username AND PASSWORD=@password";

            connection.Open();

            using var reader = connection.ExecuteReader(
                sql,
                new
                {
                    username = request.Username,
                    password = request.Password
                });

            if (!reader.Read())
                return Result<AuthenticateUserResponse>.InvalidDataError(
                    "Account does not exist or the password is incorrect.");

            var response = new AuthenticateUserResponse(Convert.ToString(reader[0]), string.Empty);

            return Result<AuthenticateUserResponse>.Success(response);
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<AuthenticateUserResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
