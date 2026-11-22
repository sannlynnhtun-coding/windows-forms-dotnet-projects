using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

public sealed class StudentEnrollmentGetLevelSubjectsService(IDatabaseConnections connections)
{
    public Result<GetLevelSubjectsResponse> GetLevelSubjects(GetLevelSubjectsRequest request)
    {
        #region Get Level Subjects

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT SUBJ_CODE AS Subject,SUBJ_DESCRIPTION AS Description FROM subject WHERE YR=@level",
                ("@level", request.Level));

            return Result<GetLevelSubjectsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetLevelSubjectsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetLevelSubjectsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
