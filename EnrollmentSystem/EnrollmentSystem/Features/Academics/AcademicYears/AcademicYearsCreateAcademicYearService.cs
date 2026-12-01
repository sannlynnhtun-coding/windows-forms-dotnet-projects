using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.AcademicYears;

public sealed class AcademicYearsCreateAcademicYearService(IDatabaseConnections connections)
{
    public Result<CreateAcademicYearResponse> CreateAcademicYear(CreateAcademicYearRequest request)
    {
        #region Validate input

        if (request.Name.IsNullOrEmpty() || request.Name == "Select")
            return Result<CreateAcademicYearResponse>.ValidationError("Complete all required fields.");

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
                "SELECT COUNT(*) FROM ay WHERE ACADYR=@name",
                ("@name", request.Name))) > 0)
                return Result<CreateAcademicYearResponse>.DuplicateRecordError("This record already exists.");

            var command = connection.Sql(
                transaction,
                "INSERT INTO ay(ACADYR) VALUES(@name)",
                ("@name", request.Name));

            if (connection.Execute(command) == 0)
                return Result<CreateAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<CreateAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateAcademicYearResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateAcademicYearResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
