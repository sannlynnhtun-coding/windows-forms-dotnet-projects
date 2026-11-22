using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.CreateLevel;

public sealed class CreateLevelService(IDatabaseConnections connections)
{
    public Result<CreateLevelResponse> Execute(CreateLevelRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Name == "Select")
            return Result<CreateLevelResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

            using (var duplicate = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM level WHERE LEVEL=@name",
                ("@name", request.Name)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<CreateLevelResponse>.DuplicateRecordError("This record already exists.");

            using var command = Sql.Command(
                connection,
                transaction,
                "INSERT INTO level(LEVEL) VALUES(@name)",
                ("@name", request.Name));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateLevelResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<CreateLevelResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<CreateLevelResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateLevelResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
