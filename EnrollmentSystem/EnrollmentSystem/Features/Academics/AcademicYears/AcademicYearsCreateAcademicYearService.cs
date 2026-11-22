using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using (var duplicate = connection.CreateSqlCommand(
                transaction,
                "SELECT COUNT(*) FROM ay WHERE ACADYR=@name",
                ("@name", request.Name)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<CreateAcademicYearResponse>.DuplicateRecordError("This record already exists.");

            using var command = connection.CreateSqlCommand(
                transaction,
                "INSERT INTO ay(ACADYR) VALUES(@name)",
                ("@name", request.Name));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<CreateAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
