using Shared;
using System;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Security.SignIn;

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
            using var connection = connections.CreateConnection();

            connection.Open();

            using var reader = connection.ExecuteReader(
                "SELECT ACCOUNT_USERNAME, ACCOUNT_TYPE FROM useraccounts WHERE ACCOUNT_USERNAME=@username AND ACCOUNT_PASSWORD=@password",
                new
                {
                    username = request.Username,
                    password = request.Password.LegacyPasswordHash()
                });

            if (!reader.Read())
                return Result<AuthenticateUserResponse>.InvalidDataError(
                    "Account does not exist or the password is incorrect.");

            var response = new AuthenticateUserResponse(Convert.ToString(reader[0]), Convert.ToString(reader[1]));

            return Result<AuthenticateUserResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
