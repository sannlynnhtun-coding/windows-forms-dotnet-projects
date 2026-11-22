using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.GetStudentsByGenderReport;

public sealed class GetStudentsByGenderReportService(IDatabaseConnections connections)
{
    public Result<GetStudentsByGenderReportResponse> Execute(GetStudentsByGenderReportRequest request)
    {
        #region Get Students By Gender Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = Sql.Read(
                connection,
                "SELECT s.IDNO,CONCAT(LNAME,' , ',FNAME,' ',MNAME) AS Name,SEX,AGE,HOME_ADD,AY,YR,STATUS FROM tblstudent s JOIN schoolyr sy ON s.IDNO=sy.IDNO WHERE YR=@level AND AY=@year AND SECTION=@section",
                ("@level", request.Level),
                ("@year", request.AcademicYear),
                ("@section", request.Section));

            return Result<GetStudentsByGenderReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetStudentsByGenderReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetStudentsByGenderReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
