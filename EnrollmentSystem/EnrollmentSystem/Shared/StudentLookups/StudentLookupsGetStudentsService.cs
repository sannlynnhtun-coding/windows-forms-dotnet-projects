using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Shared.StudentLookups;

public sealed class StudentLookupsGetStudentsService(IDatabaseConnections connections)
{
    public Result<GetStudentsResponse> GetStudents(GetStudentsRequest request)
    {
        #region Get Students

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT IDNO,(FNAME || ' ' || LNAME || ' ' || MNAME) AS 'FULL NAME',SEX,AGE,HOME_ADD AS ADDRESS FROM tblstudent WHERE (FNAME || ' ' || LNAME || ' ' || MNAME) LIKE @search OR FNAME LIKE @search OR LNAME LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetStudentsResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
        {
            return Result<GetStudentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStudentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
