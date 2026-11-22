using Shared;
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using EnrollmentSystem.Shared;

namespace EnrollmentSystem.Features.Enrollment.StudentEnrollment;

public sealed class StudentEnrollmentGetEnrolledSubjectsReportService(IDatabaseConnections connections)
{
    public Result<GetEnrolledSubjectsReportResponse> GetEnrolledSubjectsReport(GetEnrolledSubjectsReportRequest request)
    {
        #region Get Enrolled Subjects Report

        try
        {
            using var connection = connections.CreateConnection();

            connection.Open();

            var table = connection.ReadTable(
                "SELECT CONCAT(FNAME,' ',LNAME,' ',MNAME) AS NAME,LEVEL,SECTION,l.AY,SUBJ_CODE,SUBJ_DESCRIPTION,s.IDNO FROM tblstudent s JOIN tblstudupdatelevel l ON s.IDNO=l.IDNO JOIN schoolyr sy ON sy.IDNO=l.IDNO AND sy.AY=l.AY JOIN grades g ON g.IDNO=s.IDNO AND g.SYID=sy.SYID JOIN subject sub ON sub.SUBJ_ID=g.SUBJ_ID WHERE s.IDNO=@id",
                ("@id", request.Id));

            return Result<GetEnrolledSubjectsReportResponse>.Success(new(table));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Result<GetEnrolledSubjectsReportResponse>.DuplicateRecordError("This record already exists.");
        }
        catch (Exception ex)
        {
            return Result<GetEnrolledSubjectsReportResponse>.SystemError(ex.Message);
        }

        #endregion
    }
}
