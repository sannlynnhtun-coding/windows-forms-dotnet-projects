using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.DeleteSubject;

public sealed class DeleteSubjectService(IDatabaseConnections connections)
{
    public Result<DeleteSubjectResponse> Execute(DeleteSubjectRequest request)
    {
        #region Delete Subject

        if (request.Id.IsNullOrEmpty() || request.Id == "Select")
            return Result<DeleteSubjectResponse>.ValidationError("Complete all required fields.");

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = Sql.Command(
                connection,
                null,
                "DELETE FROM subject WHERE SUBJ_ID=@id",
                ("@id", request.Id));

            if (command.ExecuteNonQuery() == 0)
                return Result<DeleteSubjectResponse>.NotFoundError("Record not found.");

            return Result<DeleteSubjectResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
