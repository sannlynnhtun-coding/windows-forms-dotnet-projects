using Shared;
using System;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem.Features.Security.SignIn;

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

            var username = connection.QueryFirstOrDefault<string>(
                "SELECT U_UNAME FROM tblUser WHERE U_UNAME=@username AND U_PASS=@password",
                new
                {
                    username = request.Username,
                    password = request.Password
                });

            if (username is null)
                return Result<AuthenticateUserResponse>.InvalidDataError(
                    "Account does not exist or the password is incorrect.");

            var response = new AuthenticateUserResponse(username, string.Empty);

            return Result<AuthenticateUserResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
