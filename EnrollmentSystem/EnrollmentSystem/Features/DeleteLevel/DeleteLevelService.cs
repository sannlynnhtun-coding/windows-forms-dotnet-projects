using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.DeleteLevel;

public sealed class DeleteLevelService(IDatabaseConnections connections)
{
    public Result<DeleteLevelResponse> Execute(DeleteLevelRequest request)
    {
        #region Delete Level

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteLevelResponse>.ValidationError("Complete all required fields.");

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = Sql.Command(
                connection,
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
