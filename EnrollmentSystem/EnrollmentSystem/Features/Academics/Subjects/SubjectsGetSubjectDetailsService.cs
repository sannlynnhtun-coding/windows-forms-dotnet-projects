using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Subjects;

public sealed class SubjectsGetSubjectDetailsService(IDatabaseConnections connections)
{
    public Result<GetSubjectDetailsResponse> GetSubjectDetails(GetSubjectDetailsRequest request)
    {
        #region Get Subject Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable("SELECT * FROM subject WHERE SUBJ_ID=@id", ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetSubjectDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetSubjectDetailsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetSubjectDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSubjectDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
