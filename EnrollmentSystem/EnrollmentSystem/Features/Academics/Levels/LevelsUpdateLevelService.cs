using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Levels;

public sealed class LevelsUpdateLevelService(IDatabaseConnections connections)
{
    public Result<UpdateLevelResponse> UpdateLevel(UpdateLevelRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Name.IsNullOrEmpty()
            || request.Name == "Select")
            return Result<UpdateLevelResponse>.ValidationError("Complete all required fields.");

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
                "SELECT COUNT(*) FROM level WHERE LEVEL=@name AND YR_ID<>@id",
                ("@id", request.Id),
                ("@name", request.Name))) > 0)
                return Result<UpdateLevelResponse>.DuplicateRecordError("This record already exists.");

            var command = connection.Sql(
                transaction,
                "UPDATE level SET LEVEL=@name WHERE YR_ID=@id",
                ("@id", request.Id),
                ("@name", request.Name));

            if (connection.Execute(command) == 0)
                return Result<UpdateLevelResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateLevelResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateLevelResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateLevelResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
