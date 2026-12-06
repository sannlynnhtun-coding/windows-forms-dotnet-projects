using Shared;
using System;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Security.SignIn;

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
                "SELECT userName FROM tblUsers WHERE userName = @Username AND password = @Password",
                request);

            if (username is null)
                return Result<AuthenticateUserResponse>.InvalidDataError("Wrong Username and/or Password.");

            return Result<AuthenticateUserResponse>.Success(new(username, string.Empty));
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
