using Shared;
using System;
using System.Data;
using System.Linq;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Reports.EnrollmentReports;

public sealed class EnrollmentReportsGetStudentsByGenderReportService(IDatabaseConnections connections)
{
    public Result<GetStudentsByGenderReportResponse> GetStudentsByGenderReport(GetStudentsByGenderReportRequest request)
    {
        #region Get Students By Gender Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT s.IDNO,(LNAME || ' , ' || FNAME || ' ' || MNAME) AS Name,SEX,AGE,HOME_ADD,AY,YR,STATUS FROM tblstudent s JOIN schoolyr sy ON s.IDNO=sy.IDNO WHERE YR=@level AND AY=@year AND SECTION=@section",
                ("@level", request.Level),
                ("@year", request.AcademicYear),
                ("@section", request.Section));

            return Result<GetStudentsByGenderReportResponse>.Success(new(table));
        }
        catch (SqliteException ex) when (ex.IsDuplicateRecord())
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
