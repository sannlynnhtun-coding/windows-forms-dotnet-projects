namespace FitnessTrackingApp;

internal sealed class AccountRegisterService(FitnessDatabase database)
{
    public Result<RegisterResponse> Register(RegisterRequest request)
    {
        #region Validate the password

        if (request.Password.Length < 12 || !request.Password.Any(char.IsUpper) || !request.Password.Any(char.IsLower))
            return Result<RegisterResponse>.ValidationError(
                "Password must be at least 12 characters with 1 uppercase and 1 lowercase letter.");

        #endregion

        #region Create the account and report a duplicate username

        using var connection = database.OpenConnection();

        try
        {
            connection.Execute("INSERT INTO Users (Username, Password) VALUES (@Username, @Password)", request);

            return Result<RegisterResponse>.Success(new RegisterResponse(request.Username), "Registration successful!");
        }
        catch (Turso.Data.Sqlite.SqliteException exception) when (TursoDatabase.TursoDb.IsDuplicateRecord(exception))
        {
            return Result<RegisterResponse>.DuplicateRecordError("Username already exists.");
        }
        catch (MySql.Data.MySqlClient.MySqlException exception) when (exception.Number == 1062)
        {
            return Result<RegisterResponse>.DuplicateRecordError("Username already exists.");
        }

        #endregion
    }
}
