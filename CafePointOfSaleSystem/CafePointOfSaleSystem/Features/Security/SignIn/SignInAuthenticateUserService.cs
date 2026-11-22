using Shared;
using System;
using System.Data.Entity;
using System.Linq;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Security.SignIn;

public sealed class SignInAuthenticateUserService(Func<CafePointOfSaleSystem.Database1Entities> createContext)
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
            using var context = createContext();
            var user = context
                .tblUsers
                .AsNoTracking()
                .Where(user => user.userName == request.Username)
                .ToList()
                .FirstOrDefault(
                    user => string.Equals(
                    user.userName,
                    request.Username,
                    StringComparison.Ordinal)
                    && string.Equals(user.password, request.Password, StringComparison.Ordinal));

            return user == null ? Result<AuthenticateUserResponse>.InvalidDataError("Wrong Username and/or Password.") : Result<AuthenticateUserResponse>.Success(
                new(
                user.userName,
                string.Empty));
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
