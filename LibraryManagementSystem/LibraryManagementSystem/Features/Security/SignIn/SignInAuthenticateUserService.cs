using Shared;
using System;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem.Features.Security.SignIn;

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
            command.CommandText = "SELECT User_name FROM tbluser WHERE User_name=@username AND Pass=SHA1(@password)";

            var username = command.CreateParameter();
            username.ParameterName = "@username";
            username.DbType = System.Data.DbType.String;
            username.Value = request.Username;

            var password = command.CreateParameter();
            password.ParameterName = "@password";
            password.DbType = System.Data.DbType.String;
            password.Value = request.Password;

            command.Parameters.Add(username);
            command.Parameters.Add(password);

            connection.Open();

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return Result<AuthenticateUserResponse>.InvalidDataError(
                    "Account does not exist or the password is incorrect.");

            var response = new AuthenticateUserResponse(Convert.ToString(reader[0]), string.Empty);

            return Result<AuthenticateUserResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<AuthenticateUserResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
