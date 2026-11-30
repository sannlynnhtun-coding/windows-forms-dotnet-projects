using Shared;
using System;
using System.Data;
using System.Linq;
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
            var command = connection.Sql(
                transaction,
                "DELETE FROM ay WHERE AY_ID=@id",
                ("@id", request.Id));

            if (connection.Execute(command) == 0)
                return Result<DeleteAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<DeleteAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
