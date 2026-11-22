using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.CreateSubject;

public sealed class CreateSubjectService(IDatabaseConnections connections)
{
    public Result<CreateSubjectResponse> Execute(CreateSubjectRequest request)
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

            using var command = Sql.Command(
                connection,
                null,
                "INSERT INTO subject(SUBJ_CODE,SUBJ_DESCRIPTION,YR) VALUES(@code,@description,@level)",
                ("@code", request.Code),
                ("@description", request.Description),
                ("@level", request.Level));

            if (command.ExecuteNonQuery() == 0)
                return Result<CreateSubjectResponse>.NotFoundError("Record not found.");

            return Result<CreateSubjectResponse>.Success(new(), "Saved successfully.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
