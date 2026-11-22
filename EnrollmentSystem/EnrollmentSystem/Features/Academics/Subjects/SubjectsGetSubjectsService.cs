using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Academics.Subjects;

public sealed class SubjectsGetSubjectsService(IDatabaseConnections connections)
{
    public Result<GetSubjectsResponse> GetSubjects(GetSubjectsRequest request)
    {
        #region Get Subjects

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT SUBJ_ID AS SubjectID,SUBJ_CODE AS Subject,SUBJ_DESCRIPTION AS Description,YR AS Level FROM subject WHERE SUBJ_CODE LIKE @search OR SUBJ_DESCRIPTION LIKE @search OR SUBJ_ID LIKE @search OR YR LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetSubjectsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetSubjectsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetSubjectsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
