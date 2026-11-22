using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.UpdateLevel;

public sealed class UpdateLevelService(IDatabaseConnections connections)
{
    public Result<UpdateLevelResponse> Execute(UpdateLevelRequest request)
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

            using (var duplicate = Sql.Command(
                connection,
                transaction,
                "SELECT COUNT(*) FROM level WHERE LEVEL=@name AND YR_ID<>@id",
                ("@id", request.Id),
                ("@name", request.Name)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<UpdateLevelResponse>.DuplicateRecordError("This record already exists.");

            using var command = Sql.Command(
                connection,
                transaction,
                "UPDATE level SET LEVEL=@name WHERE YR_ID=@id",
                ("@id", request.Id),
                ("@name", request.Name));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateLevelResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateLevelResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
