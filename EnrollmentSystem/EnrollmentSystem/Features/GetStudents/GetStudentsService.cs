using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetStudents;

public sealed class GetStudentsService(IDatabaseConnections connections)
{
    public Result<GetStudentsResponse> Execute(GetStudentsRequest request)
    {
        #region Get Students

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT IDNO,CONCAT(FNAME,' ',LNAME,' ',MNAME) AS 'FULL NAME',SEX,AGE,HOME_ADD AS ADDRESS FROM tblstudent WHERE CONCAT(FNAME,' ',LNAME,' ',MNAME) LIKE @search OR FNAME LIKE @search OR LNAME LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetStudentsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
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
