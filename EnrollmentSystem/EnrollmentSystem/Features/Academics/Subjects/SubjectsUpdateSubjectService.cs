using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Subjects;

public sealed class SubjectsUpdateSubjectService(IDatabaseConnections connections)
{
    public Result<UpdateSubjectResponse> UpdateSubject(UpdateSubjectRequest request)
    {
        #region Validate input

        if (request.Id.IsNullOrEmpty() || request.Id == "Select" || request.Code.IsNullOrEmpty()
            || request.Code == "Select"
            || request.Description.IsNullOrEmpty()
            || request.Description == "Select"
            || request.Level.IsNullOrEmpty()
            || request.Level == "Select")
            return Result<UpdateSubjectResponse>.ValidationError("Complete all required fields.");

        #endregion

        #region Execute operation and handle failures

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            using var command = connection.CreateSqlCommand(
                null,
                "UPDATE subject SET SUBJ_CODE=@code,SUBJ_DESCRIPTION=@description,YR=@level WHERE SUBJ_ID=@id",
                ("@id", request.Id),
                ("@code", request.Code),
                ("@description", request.Description),
                ("@level", request.Level));

            if (command.ExecuteNonQuery() == 0)
                return Result<UpdateSubjectResponse>.NotFoundError("Record not found.");

            return Result<UpdateSubjectResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<UpdateSubjectResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<UpdateSubjectResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
