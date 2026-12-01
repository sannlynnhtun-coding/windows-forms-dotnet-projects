using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Levels;

public sealed class LevelsCreateLevelService(IDatabaseConnections connections)
{
    public Result<CreateLevelResponse> CreateLevel(CreateLevelRequest request)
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

            if (connection.ExecuteScalar<int>(
                connection.Sql(
                transaction,
                "SELECT COUNT(*) FROM level WHERE LEVEL=@name",
                ("@name", request.Name))) > 0)
                return Result<CreateLevelResponse>.DuplicateRecordError("This record already exists.");

            var command = connection.Sql(
                transaction,
                "INSERT INTO level(LEVEL,LEVEL_DESCRIPTION) VALUES(@name,'')",
                ("@name", request.Name));

            if (connection.Execute(command) == 0)
                return Result<CreateLevelResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<CreateLevelResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
