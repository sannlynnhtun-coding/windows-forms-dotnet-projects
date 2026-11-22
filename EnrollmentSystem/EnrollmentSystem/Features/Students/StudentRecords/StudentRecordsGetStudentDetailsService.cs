using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Students.StudentRecords;

public sealed class StudentRecordsGetStudentDetailsService(IDatabaseConnections connections)
{
    public Result<GetStudentDetailsResponse> GetStudentDetails(GetStudentDetailsRequest request)
    {
        #region Get Student Details

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT s.*,r.NSO,r.PICID,r.REPORTCARD,r.CERTIFICATE_OF_TRANSFER FROM tblstudent s LEFT JOIN tblrequirements r ON s.IDNO=r.IDNO WHERE s.IDNO=@id",
                ("@id", request.Id));

            if (table.Rows.Count == 0)
                return Result<GetStudentDetailsResponse>.NotFoundError("Record not found.");

            return Result<GetStudentDetailsResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetStudentDetailsResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStudentDetailsResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
