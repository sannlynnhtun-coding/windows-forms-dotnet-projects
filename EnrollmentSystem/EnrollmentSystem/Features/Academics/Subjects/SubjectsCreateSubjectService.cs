using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Subjects;

public sealed class SubjectsCreateSubjectService(IDatabaseConnections connections)
{
    public Result<CreateSubjectResponse> CreateSubject(CreateSubjectRequest request)
    {
        #region Validate input

        if (request.Code.IsNullOrEmpty() || request.Code == "Select"
            || request.Description.IsNullOrEmpty()
            || request.Description == "Select"
            || request.Level.IsNullOrEmpty()
            || request.Level == "Select")
            return Result<CreateSubjectResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var command = connection.Sql(
                null,
                "INSERT INTO subject(SUBJ_CODE,SUBJ_DESCRIPTION,YR,UNIT,AY) VALUES(@code,@description,@level,0,'')",
                ("@code", request.Code),
                ("@description", request.Description),
                ("@level", request.Level));

            if (connection.Execute(command) == 0)
                return Result<CreateSubjectResponse>.NotFoundError("Record not found.");

            return Result<CreateSubjectResponse>.Success(new(), "Saved successfully.");
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<CreateSubjectResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<CreateSubjectResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
