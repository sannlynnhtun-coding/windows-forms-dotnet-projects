using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetEnrollmentStudent;

public sealed class GetEnrollmentStudentService(IDatabaseConnections connections)
{
    public Result<GetEnrollmentStudentResponse> Execute(GetEnrollmentStudentRequest request)
    {
        #region Get Enrollment Student

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT s.IDNO,CONCAT(LNAME,', ',FNAME,' ',MNAME) AS FullName,COALESCE(l.LEVEL,'New') AS LEVEL,COALESCE(l.SECTION,'New') AS SECTION FROM tblstudent s LEFT JOIN tblstudupdatelevel l ON s.IDNO=l.IDNO WHERE s.IDNO=@id",
                ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetEnrollmentStudentResponse>.NotFoundError("Record not found.");

            return Result<GetEnrollmentStudentResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEnrollmentStudentResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEnrollmentStudentResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
