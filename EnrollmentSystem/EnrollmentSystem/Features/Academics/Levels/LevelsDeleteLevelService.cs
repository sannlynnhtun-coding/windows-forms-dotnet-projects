using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Levels;

public sealed class LevelsDeleteLevelService(IDatabaseConnections connections)
{
    public Result<DeleteLevelResponse> DeleteLevel(DeleteLevelRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteLevelResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = connection.CreateSqlCommand(
                transaction,
                "DELETE FROM level WHERE YR_ID=@id",
                ("@id", request.Id));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteLevelResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<DeleteLevelResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteLevelResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteLevelResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
