using Shared;
using System;
using HumanResourceManagementSystem.Shared;

namespace HumanResourceManagementSystem.Features.Security.SignIn;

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
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Username, Password FROM Login WHERE Username=@username";

            var username = command.CreateParameter();
            username.ParameterName = "@username";
            username.DbType = System.Data.DbType.String;
            username.Value = request.Username;

            command.Parameters.Add(username);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return Result<AuthenticateUserResponse>.InvalidDataError(
                    "Account does not exist or the password is incorrect.");

            string storedUsername = Convert.ToString(reader[0]);
            string storedPassword = Convert.ToString(reader[1]);

            if (reader.Read())
                return Result<AuthenticateUserResponse>.DuplicateRecordError(
                    "More than one account uses this username.");

            if (!string.Equals(storedPassword, request.Password, StringComparison.Ordinal))
                return Result<AuthenticateUserResponse>.InvalidDataError("Password not Valid, Please TryAgain");

            var response = new AuthenticateUserResponse(storedUsername, string.Empty);

            return Result<AuthenticateUserResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
