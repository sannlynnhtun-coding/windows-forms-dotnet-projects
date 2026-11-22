using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.AcademicYears;

public sealed class AcademicYearsDeleteAcademicYearService(IDatabaseConnections connections)
{
    public Result<DeleteAcademicYearResponse> DeleteAcademicYear(DeleteAcademicYearRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteAcademicYearResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            using var command = connection.CreateSqlCommand(
                transaction,
                "DELETE FROM ay WHERE AY_ID=@id",
                ("@id", request.Id));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<DeleteAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<DeleteAcademicYearResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteAcademicYearResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
