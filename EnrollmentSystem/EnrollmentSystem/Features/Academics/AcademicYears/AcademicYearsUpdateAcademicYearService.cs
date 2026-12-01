using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.AcademicYears;

public sealed class AcademicYearsUpdateAcademicYearService(IDatabaseConnections connections)
{
    public Result<UpdateAcademicYearResponse> UpdateAcademicYear(UpdateAcademicYearRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Name.IsNullOrEmpty()
            || request.Name == "Select")
            return Result<UpdateAcademicYearResponse>.ValidationError("Complete all required fields.");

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
                "SELECT COUNT(*) FROM ay WHERE ACADYR=@name AND AY_ID<>@id",
                ("@id", request.Id),
                ("@name", request.Name))) > 0)
                return Result<UpdateAcademicYearResponse>.DuplicateRecordError("This record already exists.");

            var command = connection.Sql(
                transaction,
                "UPDATE ay SET ACADYR=@name WHERE AY_ID=@id",
                ("@id", request.Id),
                ("@name", request.Name));

            if (connection.Execute(command) == 0)
                return Result<UpdateAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<UpdateAcademicYearResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateAcademicYearResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
