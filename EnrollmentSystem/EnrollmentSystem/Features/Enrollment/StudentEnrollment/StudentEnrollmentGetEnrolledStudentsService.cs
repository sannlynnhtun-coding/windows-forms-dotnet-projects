using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

public sealed class StudentEnrollmentGetEnrolledStudentsService(IDatabaseConnections connections)
{
    public Result<GetEnrolledStudentsResponse> GetEnrolledStudents(GetEnrolledStudentsRequest request)
    {
        #region Get Enrolled Students

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT s.IDNO,CONCAT(FNAME,' ',LNAME,' ',MNAME) AS 'FULL NAME',SEX,AGE,HOME_ADD AS ADDRESS,LEVEL,SECTION,AY FROM tblstudent s JOIN tblstudupdatelevel sl ON s.IDNO=sl.IDNO WHERE CONCAT(FNAME,' ',LNAME,' ',MNAME) LIKE @search OR LEVEL LIKE @search OR SECTION LIKE @search OR AY LIKE @search",
                ("@search", "%" + request.Search + "%"));

            return Result<GetEnrolledStudentsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEnrolledStudentsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEnrolledStudentsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
