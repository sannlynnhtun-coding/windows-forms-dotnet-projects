using Shared;
using System;
using System.Linq;
using System.Data.Entity;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem.Features.Security.Registration;

public sealed class RegistrationRegisterUserService(Func<Database1Entities> createContext)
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
            using var context = createContext();

            if (context.tblUsers.AsNoTracking().Where(user => user.userName == request.Username).ToList().Any(
                user => string.Equals(
                user.userName,
                request.Username,
                StringComparison.Ordinal)))
                return Result<RegisterUserResponse>.DuplicateRecordError(
                    "Username already exists, please pick another one.");

            var user = new tblUsers
            {
                userName = request.Username,
                password = request.Password,
                name = request.Name,
                surname = request.Surname,
                email = request.Email
            };

            context.tblUsers.Add(user);

            context.SaveChanges();

            return Result<RegisterUserResponse>.Success(new(user.userName), "Successfully registered");
        }
        catch (Exception ex)
        {
            return Result<RegisterUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
