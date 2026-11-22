using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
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

            using (var duplicate = connection.CreateSqlCommand(
                transaction,
                "SELECT COUNT(*) FROM ay WHERE ACADYR=@name AND AY_ID<>@id",
                ("@id", request.Id),
                ("@name", request.Name)))
                if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
                    return Result<UpdateAcademicYearResponse>.DuplicateRecordError("This record already exists.");

            using var command = connection.CreateSqlCommand(
                transaction,
                "UPDATE ay SET ACADYR=@name WHERE AY_ID=@id",
                ("@id", request.Id),
                ("@name", request.Name));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateAcademicYearResponse>.NotFoundError("Record not found.");

            transaction.Commit();

            return Result<UpdateAcademicYearResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
