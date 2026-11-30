using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Subjects;

public sealed class SubjectsDeleteSubjectService(IDatabaseConnections connections)
{
    public Result<DeleteSubjectResponse> DeleteSubject(DeleteSubjectRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteSubjectResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "DELETE FROM subject WHERE SUBJ_ID=@id",
                ("@id", request.Id));

            if (connection.Execute(command) == 0)
                return Result<DeleteSubjectResponse>.NotFoundError("Record not found.");

            return Result<DeleteSubjectResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<DeleteSubjectResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<DeleteSubjectResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
